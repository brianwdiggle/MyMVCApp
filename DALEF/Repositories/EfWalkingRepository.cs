using GeoUK.Coordinates;
using Microsoft.EntityFrameworkCore;
using MyMVCApp.DALEF.Context;
using MyMVCApp.DALEF.Entities;
using MyMVCApp.DALEF.Interfaces;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;

namespace MyMVCApp.DALEF.Repositories
{
    public class EfWalkingRepository : IWalkingRepository, IDisposable
    {
        private readonly AppDbContext _db;

        public EfWalkingRepository(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentNullException(nameof(connectionString));

            _db = DbContextFactory.Create(connectionString);
        }

        //----- Walk related methods -----------

        public int AddWalk(Walk walk)
        {
            _db.Walks.Add(walk);
            _db.SaveChanges();
            
            return walk.WalkId;
        }

        public int AddWalkSummitsVisited(List<HillAscent> summits)
        {
            if (summits == null || !summits.Any()) return 0;

            _db.HillAscent.AddRange(summits);
            return _db.SaveChanges();
        }

        public int AddWalkAssociatedFiles(List<Walk_AssociatedFile> assocfiles)
        {
            if (assocfiles == null || !assocfiles.Any()) return 0;

            _db.Walk_AssociatedFiles.AddRange(assocfiles);
            return _db.SaveChanges();
        }

        public List<Walk_AssociatedFile> GetWalkAssociatedFiles(int walkid)
        {

            return _db.Walk_AssociatedFiles
                      .Where(f => f.WalkId == walkid)
                      .OrderBy(d => d.WalkAssociatedFileName)
                      .ToList();
        }

        public IQueryable<Walk_AssociatedFile> GetWalkAuxilliaryFiles(int walkid)
        {
            // TODO: Add your auxiliary file type filter condition from SqlWalkingRepository
            IQueryable<Walk_AssociatedFile> walkAssociatedFiles =
                from associatedfile in _db.Walk_AssociatedFiles
                where associatedfile.WalkId == walkid && associatedfile.WalkAssociatedFileType != "Image"
                select associatedfile;

            return walkAssociatedFiles;
        }

        public IQueryable<Walk> FindAllWalks()
        {
            return _db.Walks
                      .Include(w => w.WalkAreaNameNavigation);
        }

        public IQueryable<Walk> FindWalksByArea(string strAreaName)
        {
            return _db.Walks.Where(w => w.WalkAreaName == strAreaName)
                          .Include(w => w.WalkAreaNameNavigation);
        }

        public Walk GetWalkDetails(int id)
        {
            var walk = _db.Walks
                          .Include(w => w.WalkAreaNameNavigation)
                          .Include(w => w.WalkTypeNavigation)
                          .Include(w => w.HillAscent)
                              .ThenInclude(ha => ha.HillnumberNavigation)
                          .Include(w => w.Walk_AssociatedFiles)
                          .Include(w => w.Marker)
                          .Include(w => w.Marker_Observation)
                              .ThenInclude(mo => mo.Marker)
                          .FirstOrDefault(w => w.WalkId == id);

            if (walk != null && walk.Walk_AssociatedFiles != null)
            {
                walk.Walk_AssociatedFiles = walk.Walk_AssociatedFiles
                                                .OrderBy(f => f.WalkAssociatedFileSequence)
                                                .ToList();
            }

            return walk;
        }

        public void UpdateWalkDetails(Walk walk, NameValueCollection oForm, string strRootPath)
        {
            using (var transaction = _db.Database.BeginTransaction())
            {
                try
                {
                    // 1. Update walk properties from form variables
                    WalkingStick.FillWalkFromFormVariables(ref walk, oForm);

                    if (_db.Entry(walk).State == EntityState.Detached)
                    {
                        var existingWalk = _db.Walks.FirstOrDefault(w => w.WalkId == walk.WalkId);
                        if (existingWalk != null)
                        {
                            _db.Entry(existingWalk).CurrentValues.SetValues(walk);
                        }
                    }

                    // 2. Replace hill ascents
                    this.DeleteHillAscentsForWalk(walk.WalkId);
                    List<HillAscent> arHillAscents = WalkingStick.FillHillAscentsFromFormVariables(walk.WalkId, oForm);
                    this.AddWalkSummitsVisited(arHillAscents);

                    // 3. Replace associated files (updated existing + newly uploaded)
                    this.DeleteAssociateFilesForWalk(walk.WalkId);
                    List<Walk_AssociatedFile> arAssociatedFiles = WalkingStick.FillExistingAssociatedFilesFromFormVariables(walk.WalkId, oForm, strRootPath);
                    this.AddWalkAssociatedFiles(arAssociatedFiles);

                    arAssociatedFiles = WalkingStick.FillHillAssociatedFilesFromFormVariables(walk.WalkId, oForm, strRootPath);
                    this.AddWalkAssociatedFiles(arAssociatedFiles);

                    // 4. Associate markers created by AJAX call and add marker observations
                    this.AssociateMarkersWithWalk(oForm, walk.WalkId);

                    // 5. Commit all remaining changes (Walk updates + Marker associations/observations)
                    _db.SaveChanges();
                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        public void DeleteWalk(Walk walk)
        {
            if (walk == null) return;

            if (_db.Entry(walk).State == EntityState.Detached)
            {
                _db.Walks.Attach(walk);
            }

            _db.Walks.Remove(walk);
            _db.SaveChanges();
        }

        public IQueryable<Walk> SearchForWalks(string searchTerms)
        {
            if (string.IsNullOrWhiteSpace(searchTerms))
                return _db.Walks;

            // TODO: Match exact searchable columns from SqlWalkingRepository
            return _db.Walks.Where(w => w.WalkTitle.Contains(searchTerms) || w.WalkDescription.Contains(searchTerms));
        }

        public int DeleteAssociateFilesForWalk(int iWalkID)
        {
            // 1. Temporarily disable AutoDetectChanges so clearing the collection doesn't trigger HandleConceptualNulls
            _db.ChangeTracker.AutoDetectChangesEnabled = false;

            try
            {
                var trackedWalk = _db.ChangeTracker.Entries<Walk>()
                                     .FirstOrDefault(e => e.Entity.WalkId == iWalkID)?.Entity;

                if (trackedWalk != null && trackedWalk.Walk_AssociatedFiles != null)
                {
                    trackedWalk.Walk_AssociatedFiles.Clear();
                }

                // 2. Detach all tracked Walk_AssociatedFile entities for this walk
                var trackedFiles = _db.ChangeTracker.Entries<Walk_AssociatedFile>()
                                      .Where(e => e.Entity.WalkId == iWalkID)
                                      .ToList();

                foreach (var entry in trackedFiles)
                {
                    entry.State = EntityState.Detached;
                }
            }
            finally
            {
                _db.ChangeTracker.AutoDetectChangesEnabled = true;
            }

            // 3. Delete the rows directly in SQL Server
            return _db.Database.ExecuteSqlInterpolated($"DELETE FROM dbo.Walk_AssociatedFiles WHERE WalkID = {iWalkID}");
        }


        //----- Hill related methods -------------

        public IQueryable<Hill> FindAllHills()
        {
            return _db.Hills;
        }

        /// <summary>
        /// DONE
        /// </summary>
        /// <param name="strAreaRef"></param>
        /// <returns></returns>
        public IQueryable<Hill> FindHillsByArea(string strAreaRef)
        {
            IQueryable<Hill> hills = from hillarealink in _db.Arealink
                                     where hillarealink.Arearef == strAreaRef
                                     join hill in _db.Hills on hillarealink.Hillnumber equals hill.Hillnumber
                                     orderby hill.Hillname
                                     select hill;

            return hills;
        }

        public Hill GetHillDetails(int id)
        {
            return _db.Hills
                      .Include(h => h.HillAscent)
                          .ThenInclude(ha => ha.Walk)
                      .Include(h => h.Marker)
                      .FirstOrDefault(h => h.Hillnumber == id);
        }


        public IQueryable<Hill> FindHillsAboveFeet(int iFeet)
        {
            return _db.Hills.Where(h => h.Feet >= iFeet);
        }

        public IQueryable<Hill> GetHillsByClassification(string strHillClassification)
        {
            if (!string.IsNullOrEmpty(strHillClassification))
            {
                return from hillclass in _db.Classlink
                       where hillclass.Classref == strHillClassification
                       join myHill in _db.Hills on hillclass.Hillnumber equals myHill.Hillnumber
                       orderby myHill.Hillname
                       select myHill;
            }

            return from myHill in _db.Hills
                   orderby myHill.Hillname
                   select myHill;
        }

        /// <summary>
        /// DONE
        /// </summary>
        /// <param name="strHillClassification"></param>
        /// <param name="swPoint"></param>
        /// <param name="nePoint"></param>
        /// <returns></returns>
        public IEnumerable<Hill> GetHillsInBoundsByClassification(string strHillClassification, EastingNorthing swPoint, EastingNorthing nePoint)
        {
            // ---Not as simple as that - the text in hill table given comma separated list of classifications-----
            if (strHillClassification != null)
            {
                IEnumerable<Hill> hillsinboundsinclass;

                hillsinboundsinclass = from hillclass in _db.Classlink
                                       where hillclass.Classref == strHillClassification
                                       join myHill in _db.Hills on hillclass.Hillnumber equals myHill.Hillnumber
                                       where (myHill.Xcoord != null && myHill.Ycoord != null) &&
                                             (myHill.Xcoord > swPoint.Easting && myHill.Xcoord < nePoint.Easting) &&
                                             (myHill.Ycoord > swPoint.Northing && myHill.Ycoord < nePoint.Northing)
                                       orderby myHill.Hillname
                                       select myHill;

                return hillsinboundsinclass.AsEnumerable();

            }

            return from myHill in _db.Hills orderby myHill.Hillname select myHill;
        }

        public IQueryable<Hill> FindHillsByNameLike(string strHillNamePortion)
        {
            if (string.IsNullOrWhiteSpace(strHillNamePortion))
                return Enumerable.Empty<Hill>().AsQueryable();

            string pattern = $"%{strHillNamePortion.Trim()}%";

            return _db.Hills
                      .AsNoTracking()
                      .Where(h => EF.Functions.Like(h.Hillname, pattern));
        }


        /// <summary>
        /// DONE
        /// </summary>
        /// <param name="strHillNamePortion"></param>
        /// <param name="strAreaRef"></param>
        /// <returns></returns>
        public IQueryable<Hill> FindHillsInAreaByNameLike(string strHillNamePortion, string strAreaRef)
        {
            IQueryable<Hill> hills = from hillarealink in _db.Arealink
                                     where hillarealink.Arearef.Contains(strAreaRef)
                                     join myhill in _db.Hills on hillarealink.Hillnumber equals
                                         myhill.Hillnumber
                                     orderby myhill.Hillname
                                     select myhill;

            IQueryable<Hill> returnhills = from h in hills where h.Hillname.Contains(strHillNamePortion) select h;

            return returnhills;
        }

        public void UpdateHillDetails(Walk walk)
        {
            // TODO: Copy logic from SqlWalkingRepository.UpdateHillDetails
            _db.SaveChanges();
        }

        public void DeleteHill(Walk walk)
        {
            // TODO: Copy logic from SqlWalkingRepository.DeleteHill
            _db.SaveChanges();
        }

        public IQueryable<HillAscent> GetHillAscents(int iHillId)
        {
            return _db.HillAscent.Where(ha => ha.Hillnumber == iHillId);
        }

        public int GetNumberOfHillAscentsByHillID(int iHillID)
        {
            return _db.HillAscent.Count(ha => ha.Hillnumber == iHillID);
        }

        public int DeleteHillAscentsForWalk(int iWalkID)
        {
            var ascents = _db.HillAscent.Where(ha => ha.WalkId == iWalkID).ToList();
            if (!ascents.Any()) return 0;

            _db.HillAscent.RemoveRange(ascents);
            return _db.SaveChanges();
        }

        public IQueryable<HillAscent> GetAllHillAscents()
        {
            return _db.HillAscent
                      .Include(a => a.HillnumberNavigation)
                      .Include(a => a.Walk);
        }


        public IEnumerable<Hill> GetAllHillsWithLocation()
        {
            IQueryable<Hill> qAllHillsWithLocation = from hill in _db.Hills
                                                     where hill.Xcoord != null && hill.Ycoord != null
                                                     select hill;

            return qAllHillsWithLocation.AsEnumerable();
        }

        public IEnumerable<Hill> GetAllHillsWithinBounds(EastingNorthing swPoint, EastingNorthing nePoint)
        {
            IQueryable<Hill> qAllHillsWithLocation = from hill in _db.Hills
                                                     where (hill.Xcoord != null && hill.Ycoord != null) &&
                                                           (hill.Xcoord > swPoint.Easting && hill.Xcoord < nePoint.Easting) &&
                                                           (hill.Ycoord > swPoint.Northing && hill.Ycoord < nePoint.Northing)
                                                     select hill;

            return qAllHillsWithLocation.AsEnumerable();
        }

        public IEnumerable<Hill> HillSearch(NameValueCollection oSearchForm)
        {
            // TODO: Copy dynamic search filter building from SqlWalkingRepository.HillSearch
            IQueryable<Hill> query = _db.Hills;
            return query.ToList();
        }

        //------ Hill Classifications ------------------------

        public IQueryable<Class> GetAllHillClassifications()
        {
            return _db.Class;
        }

        public string GetHillClassificationName(string strClassificationCode)
        {
            return _db.Class
                      .Where(c => c.Classref == strClassificationCode)
                      .Select(c => c.Classname)
                      .FirstOrDefault();
        }

        //----- Marker related methods ------------------

        public IQueryable<Marker> FindAllMarkers()
        {
            return _db.Marker;
        }

        public Marker GetMarkerDetails(int id)
        {
            return _db.Marker
                   .Include(m => m.HillnumberNavigation)
                   .Include(m => m.Walk)
                   .Include(m => m.Marker_Observation)
                       .ThenInclude(obs => obs.Walk)
                   .Include(m => m.Walk_AssociatedFiles)
                   .FirstOrDefault(m => m.MarkerId == id);
        }

        public IQueryable<Marker> FindMarkersByNameLike(string strNamePortion)
        {
            return _db.Marker.Where(m => m.MarkerTitle.Contains(strNamePortion));
        }

        public int UpdateMarkerDetails(Marker marker, NameValueCollection oForm)
        {
            // TODO: Copy form-mapping logic from SqlWalkingRepository.UpdateMarkerDetails
            marker.MarkerTitle = oForm["MarkerTitle"];
            marker.DateLeft = DateTime.Parse(oForm["DateLeft"]);
            marker.GpsReference = oForm["GpsReference"].Trim();
            try
            {
                marker.Hillnumber = Int16.Parse(oForm["Hillnumber"]);
            }
            catch (Exception)
            {
                marker.Hillnumber = marker.Hillnumber;
            }
            marker.LocationDescription = oForm["LocationDescription"];
            marker.Status = oForm["Status"];
            try
            {
                marker.WalkId = int.Parse(oForm["WalkId"]);
            }
            catch (Exception)
            {
                marker.WalkId = marker.WalkId;
            }

            return _db.SaveChanges();
        }

        public void DeleteMarker(Marker marker)
        {
            if (marker == null) return;

            if (_db.Entry(marker).State == EntityState.Detached)
            {
                _db.Marker.Attach(marker);
            }

            _db.Marker.Remove(marker);
            _db.SaveChanges();
        }

        public int CreateMarker(Marker marker)
        {
            _db.Marker.Add(marker);
            _db.SaveChanges();
            return marker.MarkerId;
        }

        public int AssociateMarkersWithWalk(NameValueCollection oForm, int iWalkID)
        {
            int iRetval = 0;
            var arrMarkerIDs = oForm["markers_added"].Split(':');

            // ----First associate any newly created markers (created with ajax) with the newly created walk----------------
            for (int iCounter = 0; iCounter <= arrMarkerIDs.Count() - 1; iCounter++)
            {
                if ((arrMarkerIDs[iCounter] != null
                            && (arrMarkerIDs[iCounter].Length > 0)))
                {
                    try
                    {
                        int iMarkerId = int.Parse(arrMarkerIDs[iCounter]);
                        // ----Update marker with walk ID------
                        Marker oMarker = _db.Marker.SingleOrDefault(m => m.MarkerId == iMarkerId);
                        oMarker.WalkId = iWalkID;
                        // ----Write a "created" marker observation--------
                        Marker_Observation oMarkerObs = new Marker_Observation
                        {
                            MarkerId = iMarkerId,
                            FoundFlag = false,
                            WalkId = iWalkID,
                            ObservationText = "Set in place"
                        };
                        try
                        {
                            oMarkerObs.DateOfObservation = DateTime.Parse(oForm["WalkDate"]);
                        }
                        catch (Exception)
                        {
                            oMarkerObs.DateOfObservation = DateTime.MinValue;
                        }
                        _db.MarkerObservation.Add(oMarkerObs);
                    }
                    catch (Exception)
                    {
                        iRetval = 1;
                    }
                }
            }
            int iImageCounter = 1;

            // ----Now write any marker observations necessary for newly added images either in create or edit-----------------------------
            while ((oForm[("imagerelpath" + iImageCounter)] != null
                        && (oForm[("imagerelpath" + iImageCounter)].Length > 0)))
            {
                if (oForm[("imageismarker" + iImageCounter)] == "on"
                            && !arrMarkerIDs.Contains(oForm["imagemarkerid" + iImageCounter]))
                {
                    try
                    {
                        int iMarkerId = int.Parse(oForm[("imagemarkerid" + iImageCounter)]);

                        // Retrieve the details of the marker from the db
                        Marker oMarker = _db.Marker.SingleOrDefault(m => m.MarkerId == iMarkerId);

                        // ----Write any found/not found observations. Only do so if the walk is not the walk on which the marker was created--------
                        if ((oMarker.WalkId != iWalkID))
                        {
                            //We know that the marker already exists - it is either not found or found again
                            Marker_Observation oMarkerObs = new Marker_Observation();

                            // ---If the marker is not yet associated with a walk then associate it with this walk
                            if ((oMarker.WalkId == null))
                            {
                                oMarker.WalkId = iWalkID;
                            }

                            oMarkerObs.MarkerId = iMarkerId;
                            oMarkerObs.WalkId = iWalkID;
                            if ((oForm[("imagemarkernotfound" + iImageCounter)] == "on"))
                            {
                                oMarker.Status = "Marker Left - Revisited, not found      ";
                                oMarkerObs.ObservationText = "Revisited but not found";
                                oMarkerObs.FoundFlag = false;
                            }
                            else
                            {
                                oMarkerObs.ObservationText = "Revisited and found";
                                oMarker.Status = "Marker Left - Found again               ";
                                oMarkerObs.FoundFlag = true;
                            }
                            try
                            {
                                oMarkerObs.DateOfObservation = DateTime.Parse(oForm["WalkDate"]);
                            }
                            catch (Exception)
                            {
                                oMarkerObs.DateOfObservation = DateTime.MinValue;
                            }

                            // ----Need to test that this observation has not already been inserted------
                            bool bAlreadyAdded = this.FindMarkerObservationLike(oMarkerObs);
                            if (!bAlreadyAdded)
                            {
                                _db.MarkerObservation.Add(oMarkerObs);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("An error occurred when preparing the marker observation for new images:" + ex.Message, ex);
                    }
                }
                iImageCounter++;
            }

            int iNumExistingImages = 0;
            try
            {
                iNumExistingImages = int.Parse(oForm["numexistingimages"]);
            }
            catch (Exception)
            {
            }
            // ----Now write any marker observations necessary for existing images in edit walk-----------------------------

            List<int> observationsAdded = new List<int>();

            for (int iExistingImageCount = 1; (iExistingImageCount <= iNumExistingImages); iExistingImageCount++)
            {
                if ((oForm[("existingimageismarker" + iExistingImageCount)] == "on")
                            && !arrMarkerIDs.Contains(oForm[("existingimagemarkerid" + iExistingImageCount)]))
                {
                    try
                    {
                        int iMarkerId = int.Parse(oForm[("existingimagemarkerid" + iExistingImageCount)]);
                        Marker oMarker = _db.Marker.SingleOrDefault(m => m.MarkerId == iMarkerId);
                        // ----Write any found/not found observation. Only do so if the walk is not the walk on which the marker was created--------
                        if (((oMarker.WalkId != iWalkID) || (oMarker.WalkId == null)))
                        {
                            // ---If the marker is not yet associated with a walk then associate it with this walk
                            if ((oMarker.WalkId == null))
                            {
                                oMarker.WalkId = iWalkID;
                            }
                            Marker_Observation oMarkerObs = new Marker_Observation
                            {
                                MarkerId = iMarkerId,
                                WalkId = iWalkID
                            };
                            if ((oForm[("existingimagemarkernotfound" + iExistingImageCount)] == "on"))
                            {
                                oMarker.Status = "Marker Left - Revisited, not found      ";
                                oMarkerObs.ObservationText = "Revisited but not found";
                                oMarkerObs.FoundFlag = false;
                            }
                            else
                            {
                                oMarkerObs.ObservationText = "Revisited and found";
                                oMarker.Status = "Marker Left - Found again               ";
                                oMarkerObs.FoundFlag = true;
                            }
                            try
                            {
                                oMarkerObs.DateOfObservation = DateTime.Parse(oForm["WalkDate"]);
                            }
                            catch (Exception)
                            {
                                oMarkerObs.DateOfObservation = DateTime.MinValue;
                            }
                            // ----Need to test that this observation has not already been inserted------
                            bool bAlreadyAdded = this.FindMarkerObservationLike(oMarkerObs);
                            if (!bAlreadyAdded)
                            {
                                //-- Additional check to stop adding multiple observations for the same marker--
                                if (!observationsAdded.Contains(oMarkerObs.MarkerId))
                                {
                                    _db.MarkerObservation.Add(oMarkerObs);
                                    observationsAdded.Add(oMarkerObs.MarkerId);
                                }

                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception("An error occurred when preparing the marker observation for existing images:" + ex.Message, ex);
                    }
                }
            }
            return _db.SaveChanges();
        }
        public List<Marker> GetMarkersCreatedOnWalk(int iWalkID)
        {
            return _db.Marker
            .Where(m => m.WalkId == iWalkID)
            .ToList();
        }
        public bool FindMarkerObservationLike(Marker_Observation oMarkerObs)
        {
            bool bFoundSameObs = false;
            IQueryable<Marker_Observation> q = from mo in _db.MarkerObservation
                                               where
                                                   mo.MarkerId == oMarkerObs.MarkerId
                                                   && mo.WalkId == oMarkerObs.WalkId
                                                   && mo.DateOfObservation == oMarkerObs.DateOfObservation
                                               select mo;

            if (q.Any())
            {
                bFoundSameObs = true;
            }

            return bFoundSameObs;
        }
        public IQueryable<Marker_Status> GetAllMarkerStatusOptions()
        {
            return _db.MarkerStatus;
        }
        public IEnumerable<Marker> GetAllMarkersWithLocation()
        {
             // first, get all the markers
            IQueryable<Marker> qAllMarkersWithLocation = from marker in _db.Marker
                                                         where marker.GpsReference.Length > 9 || marker.Hillnumber != null
                                                         select marker;

            return qAllMarkersWithLocation.AsEnumerable();
        }
        //------ Walking Areas -----------------------------------
        public IQueryable<Area> GetAllWalkingAreas()
        {
            return _db.Areas;
        }
        public IQueryable<Area> GetAllWalkingAreas(string strCountryCode)
        {
            return _db.Areas.Where(area => area.Country == strCountryCode).OrderBy(area => area.Shortname);
        }
        public IQueryable<Area> GetAllWalkingAreas(string strCountryCode, string strAreaType)
        {
            return _db.Areas.Where(area => area.Country == strCountryCode && area.AreaType.Equals(strAreaType)).OrderBy(area => area.Shortname);
        }
        public IQueryable<Area> FindWalkAreasByNameLike(string strNamePortion)
        {
            IQueryable<Area> q = from h in _db.Areas where h.Areaname.Contains(strNamePortion) select h;
            return q;


        }
        public IQueryable<Walk> FindWalksByTitleLike(string strTitlePortion)
        {

            IQueryable<Walk> q = from w in _db.Walks where w.WalkTitle.Contains(strTitlePortion) select w;
            return q;
        }
        public string GetWalkAreaNameFromAreaRef(string strAreaRef)
        {
            if (string.IsNullOrWhiteSpace(strAreaRef))
            {
                return string.Empty;
            }

            var oArea = _db.Areas
                           .Include(a => a.AreaTypeNavigation)
                           .AsNoTracking()
                           .FirstOrDefault(a => a.Arearef == strAreaRef);

            if (oArea == null)
            {
                return string.Empty;
            }

            string areaName = oArea.Areaname?.Trim() ?? string.Empty;
            string areaTypeName = oArea.AreaTypeNavigation?.AreaTypeName?.Trim();

            return string.IsNullOrEmpty(areaTypeName)
                ? areaName
                : $"{areaName} ({areaTypeName} region)";
        }

        public string GetWalkAreaTypeNameFromType(string strAreaType)
        {
            if (string.IsNullOrWhiteSpace(strAreaType))
            {
                return string.Empty;
            }

            var oAreaType = _db.AreaTypes
                               .AsNoTracking()
                               .FirstOrDefault(at => at.AreaTypeCode == strAreaType.Trim());

            return oAreaType?.AreaTypeName?.Trim() ?? string.Empty;
        }



        //------ Walk Types ------------------------------------
        public IQueryable<WalkType> GetWalkTypes()
        {
            IQueryable<WalkType> wts = from myWalkType in _db.WalkTypes select myWalkType;

            return wts;
        }
        //------ Associated files ------------------------------
        public IQueryable<Walk_AssociatedFile> GetAllImages()
        {

            return _db.Walk_AssociatedFiles
                      .Include(w => w.Walk)
                      .Where(walkImage => walkImage.WalkAssociatedFileType == "Image");
        }

        public IQueryable<Walk_AssociatedFile> GetAllImagesWithCaptions()
        {
            return _db.Walk_AssociatedFiles
                      .Include(w => w.Walk)
                      .Where(walkImage => walkImage.WalkAssociatedFileType == "Image"
                                       && walkImage.WalkAssociatedFileCaption != null
                                       && EF.Functions.Like(walkImage.WalkAssociatedFileCaption, "_%"));
        }


        //------ Associated File types --------------------------
        public IQueryable<Walk_AssociatedFile_Type> GetAssociatedFileTypes()
        {
            return _db.WalkAssociatedFileTypes;
        }
        //---- Progress (Stored Procedures) ---------------------
        public List<MyProgress> GetMyProgress()
        {
            // TODO: Replace dbo.YourGetMyProgressProcName with your actual stored procedure name
            return _db.MyProgressResults
            .FromSqlRaw("EXEC dbo.sp_GetMyProgress()")
            .AsNoTracking()
            .ToList();
        }
        public List<MyProgress> GetMyProgressByClassType(char cClassType)
        {
            string classTypeParam = cClassType.ToString();
            // TODO: Replace dbo.YourGetMyProgressByClassTypeProcName and @ClassType with your actual proc/param names
            return _db.MyProgressResults
            .FromSqlInterpolated($"EXEC dbo.sp_GetMyProgressByClassType @ClassType = {classTypeParam}")
            .AsNoTracking()
            .ToList();
        }
        //---- IDisposable --------------------------------------
        public void Dispose()
        {
            _db?.Dispose();
        }
    }
}
