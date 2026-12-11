using GeoUK;
using GeoUK.Coordinates;
using GeoUK.Ellipsoids;
using GeoUK.Projections;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MVCAppCore.Services;
using MVCAppCore.ViewModels;
using MyMVCApp.DALEF;
using MyMVCApp.DALEF.Entities;
using MyMVCApp.DALEF.Interfaces;
using MyMVCApp.ImagePreparer;
using MyMVCApp.Model;
using MyMVCAppCore.Extensions;

namespace MyMVCAppCore.Controllers
{
    public class WalkController : Controller
    {
        private readonly IWalkingRepository _repository;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly IAppStateService _appState;

        public WalkController(
            IWalkingRepository repository,
            IWebHostEnvironment env,
            IConfiguration configuration,
            IAppStateService appState)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _env = env ?? throw new ArgumentNullException(nameof(env));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            _appState = appState ?? throw new ArgumentNullException(nameof(appState));
        }

        private string GetImagesRootPath()
        {
            string configuredPath = _configuration["AppSettings:ImagesRootPath"] ?? "";
            if (!string.IsNullOrWhiteSpace(configuredPath))
            {
                return configuredPath.TrimEnd('/', '\\');
            }
            return GetImagesRootPath();
        }


        // GET: /Walk/
        public IActionResult Index()
        {
            ViewBag.MVCVersion = typeof(Controller).Assembly.GetName().Version;
            return View();
        }

        public IActionResult WalkingAreasByCountry(string strCountryCode, string strAreaType = "")
        {
            string strCountryName = WalkingStick.CountryNameFromCountryCode(strCountryCode);
            string strAreaTypeName = "";
            ViewData["CountryName"] = strCountryName;

            IQueryable<Area> iqWalkingAreas;

            if (string.IsNullOrEmpty(strAreaType))
            {
                iqWalkingAreas = _repository.GetAllWalkingAreas(strCountryCode);
            }
            else
            {
                iqWalkingAreas = _repository.GetAllWalkingAreas(strCountryCode, strAreaType);
                strAreaTypeName = _repository.GetWalkAreaTypeNameFromType(strAreaType);
            }

            ViewData["AreaTypeName"] = strAreaTypeName;
            return View(iqWalkingAreas);
        }

        /// <summary>
        /// Return all Hill classes
        /// </summary>
        public IActionResult HillClasses()
        {
            var iqHillClasses = _repository.GetAllHillClassifications()
                                           .OrderBy(classification => classification.Classname);

            return View(iqHillClasses);
        }

        /// <summary>
        /// Show a list of hills by area
        /// </summary>
        public IActionResult HillsByArea(string id, string orderBy = "NameAsc", int page = 1)
        {
            IQueryable<Hill> iqHillsInWalkingArea;

            if (orderBy == "NameAsc")
            {
                iqHillsInWalkingArea = _repository.FindHillsByArea(id).OrderBy(hill => hill.Hillname);
                ViewData["OrderBy"] = "Name";
                ViewData["OrderAscDesc"] = "Asc";
            }
            else if (orderBy == "NameDesc")
            {
                iqHillsInWalkingArea = _repository.FindHillsByArea(id).OrderByDescending(hill => hill.Hillname);
                ViewData["OrderBy"] = "Name";
                ViewData["OrderAscDesc"] = "Desc";
            }
            else if (orderBy == "MetresAsc")
            {
                iqHillsInWalkingArea = _repository.FindHillsByArea(id).OrderBy(hill => hill.Metres);
                ViewData["OrderBy"] = "Metres";
                ViewData["OrderAscDesc"] = "Asc";
            }
            else if (orderBy == "MetresDesc")
            {
                iqHillsInWalkingArea = _repository.FindHillsByArea(id).OrderByDescending(hill => hill.Metres);
                ViewData["OrderBy"] = "Metres";
                ViewData["OrderAscDesc"] = "Desc";
            }
            else if (orderBy == "FirstAscentDesc")
            {
                iqHillsInWalkingArea = _repository.FindHillsByArea(id).OrderByDescending(hill => hill.FirstClimbedDate);
                ViewData["OrderBy"] = "FirstAscent";
                ViewData["OrderAscDesc"] = "Desc";
            }
            else if (orderBy == "FirstAscentAsc")
            {
                iqHillsInWalkingArea = _repository.FindHillsByArea(id).OrderBy(hill => hill.FirstClimbedDate);
                ViewData["OrderBy"] = "FirstAscent";
                ViewData["OrderAscDesc"] = "Asc";
            }
            else if (orderBy == "NumberAscentDesc")
            {
                iqHillsInWalkingArea = _repository.FindHillsByArea(id).OrderByDescending(hill => hill.NumberOfAscents);
                ViewData["OrderBy"] = "NumberAscent";
                ViewData["OrderAscDesc"] = "Desc";
            }
            else if (orderBy == "NumberAscentAsc")
            {
                iqHillsInWalkingArea = _repository.FindHillsByArea(id).OrderBy(hill => hill.NumberOfAscents);
                ViewData["OrderBy"] = "NumberAscent";
                ViewData["OrderAscDesc"] = "Asc";
            }
            else
            {
                iqHillsInWalkingArea = _repository.FindHillsByArea(id);
                ViewData["OrderBy"] = "Name";
                ViewData["OrderAscDesc"] = "Asc";
            }

            int pageSize = int.Parse(_configuration["AppSettings:PAGINATION_PAGE_SIZE"] ?? "50");
            int maxPageLinks = int.Parse(_configuration["AppSettings:PAGINATION_MAX_PAGE_LINKS"] ?? "10");
            string strAreaName = _repository.GetWalkAreaNameFromAreaRef(id);

            ViewData["AreaName"] = strAreaName;

            PaginatedListMVC<Hill> iqPaginatedHills = new(
                iqHillsInWalkingArea,
                page,
                pageSize,
                Url.Action("HillsByArea", "Walk"),
                maxPageLinks,
                "?OrderBy=" + orderBy,
                "");

            int iShowMap = 0;
            List<MapMarker> lstHillMarkers = [];

            foreach (Hill oHill in iqPaginatedHills)
            {
                if (!string.IsNullOrWhiteSpace(oHill.Gridref10))
                {
                    MapMarker oMM = new()
                    {
                        OSMap10 = oHill.Gridref10,
                        popupText = WalkingStick.HillPopup(oHill),
                        numberOfAscents = oHill.NumberOfAscents
                    };
                    lstHillMarkers.Add(oMM);
                    iShowMap = 1;
                }
                else if (!string.IsNullOrWhiteSpace(oHill.Gridref))
                {
                    MapMarker oMM = new()
                    {
                        OSMap10 = WalkingStick.GridrefToGridRef10(oHill.Gridref),
                        popupText = WalkingStick.HillPopup(oHill),
                        numberOfAscents = oHill.NumberOfAscents
                    };
                    if (!string.IsNullOrEmpty(oMM.OSMap10))
                    {
                        lstHillMarkers.Add(oMM);
                        iShowMap = 1;
                    }
                }
            }

            ViewData["ShowMap"] = iShowMap;
            ViewData["HillMarkers"] = lstHillMarkers;

            return View(iqPaginatedHills);
        }

        /// <summary>
        /// Hill Details by Hillnumber
        /// </summary>
        public IActionResult HillDetails(int? id = null)
        {
            if (id == null)
            {
                return Redirect("/");
            }

            int hillID = id.Value;
            var oHillDetails = _repository.GetHillDetails(hillID);
            if (oHillDetails == null)
            {
                return Redirect("/");
            }

            int iShowMap = 1;
            bool bDisplayMapSummitMarker = true;
            List<MapMarker> lstMarkerMarkers = [];

            var oHillAscents = _repository.GetHillAscents(hillID).OrderBy(hill => hill.AscentDate);
            ViewData["HillAscents"] = oHillAscents.ToList();

            MapMarker oMM = new();

            try
            {
                oMM.popupText = WalkingStick.HillPopup(oHillDetails);
            }           catch (Exception)
            {
                oMM.popupText = oHillDetails.Hillname;
            }

            if (oHillDetails.Latitude.HasValue && oHillDetails.Longitude.HasValue)
            {
                oMM.latitude = (double)oHillDetails.Latitude.Value;
                oMM.longtitude = (double)oHillDetails.Longitude.Value;
            }
            else
            {
                iShowMap = 0;
                bDisplayMapSummitMarker = false;
            }

            oMM.numberOfAscents = oHillDetails.NumberOfAscents;

            if (bDisplayMapSummitMarker)
            {
                if (WalkingStick.ValidateGridRef10(oHillDetails.Gridref10))
                {
                    oMM.OSMap10 = oHillDetails.Gridref10;
                    lstMarkerMarkers.Add(oMM);
                }
                else if (WalkingStick.ValidateGridRef6(oHillDetails.Gridref))
                {
                    oMM.OSMap10 = oHillDetails.Gridref.Substring(0, 2) + " " + oHillDetails.Gridref.Substring(2, 3) + "00 " + oHillDetails.Gridref.Substring(5, 3) + "00";
                    lstMarkerMarkers.Add(oMM);
                }
            }

            ViewData["ShowMap"] = iShowMap;
            ViewData["MarkerMarkers"] = lstMarkerMarkers;

            return View(oHillDetails);
        }

        // -------------------------------------------------------------------------------------
        //  Function: HillsInClassification
        //  URL     : /Walk/HillsInClassification/Classref/[Pagenumber]
        //  Descr   : Return a list of hills with classification as specified by id parameter
        //            optional page parameter provides pagination.
        // --------------------------------------------------------------------------------------
        public IActionResult HillsInClassification(string? id, string orderBy = "NameAsc", int page = 1, int requestPageSize = 0)
        {
            if (id == null)
            {
                ViewData["HillClassName"] = "All Hill Classes";
            }
            else
            {
                ViewData["HillClassName"] = _repository.GetHillClassificationName(id);
            }

            IQueryable<Hill> iqHillsInClassification;

            if (orderBy == "NameAsc")
            {
                iqHillsInClassification = _repository.GetHillsByClassification(id).OrderBy(hill => hill.Hillname);
                ViewData["OrderBy"] = "Name";
                ViewData["OrderAscDesc"] = "Asc";
            }
            else if (orderBy == "NameDesc")
            {
                iqHillsInClassification = _repository.GetHillsByClassification(id).OrderByDescending(hill => hill.Hillname);
                ViewData["OrderBy"] = "Name";
                ViewData["OrderAscDesc"] = "Desc";
            }
            else if (orderBy == "MetresAsc")
            {
                iqHillsInClassification = _repository.GetHillsByClassification(id).OrderBy(hill => hill.Metres);
                ViewData["OrderBy"] = "Metres";
                ViewData["OrderAscDesc"] = "Asc";
            }
            else if (orderBy == "MetresDesc")
            {
                iqHillsInClassification = _repository.GetHillsByClassification(id).OrderByDescending(hill => hill.Metres);
                ViewData["OrderBy"] = "Metres";
                ViewData["OrderAscDesc"] = "Desc";
            }
            else if (orderBy == "FirstAscentDesc")
            {
                iqHillsInClassification = _repository.GetHillsByClassification(id).OrderByDescending(hill => hill.FirstClimbedDate);
                ViewData["OrderBy"] = "FirstAscent";
                ViewData["OrderAscDesc"] = "Desc";
            }
            else if (orderBy == "FirstAscentAsc")
            {
                iqHillsInClassification = _repository.GetHillsByClassification(id).OrderBy(hill => hill.FirstClimbedDate);
                ViewData["OrderBy"] = "FirstAscent";
                ViewData["OrderAscDesc"] = "Asc";
            }
            else if (orderBy == "NumberAscentDesc")
            {
                iqHillsInClassification = _repository.GetHillsByClassification(id).OrderByDescending(hill => hill.NumberOfAscents);
                ViewData["OrderBy"] = "NumberAscent";
                ViewData["OrderAscDesc"] = "Desc";
            }
            else if (orderBy == "NumberAscentAsc")
            {
                iqHillsInClassification = _repository.GetHillsByClassification(id).OrderBy(hill => hill.NumberOfAscents);
                ViewData["OrderBy"] = "NumberAscent";
                ViewData["OrderAscDesc"] = "Asc";
            }
            else
            {
                iqHillsInClassification = _repository.GetHillsByClassification(id);
                ViewData["OrderBy"] = "Name";
                ViewData["OrderAscDesc"] = "Asc";
            }

            int iNumClimbed = iqHillsInClassification.Count(hill => hill.NumberOfAscents > 0);
            ViewData["NumberClimbed"] = iNumClimbed;

            if (requestPageSize == 0)
            {
                requestPageSize = int.Parse(_configuration["AppSettings:PAGINATION_PAGE_SIZE"] ?? "50");
            }

            ViewData["pagesize"] = requestPageSize;
            int maxPageLinks = int.Parse(_configuration["AppSettings:PAGINATION_MAX_PAGE_LINKS"] ?? "10");

            PaginatedListMVC<Hill> iqPaginatedHills = new(
                iqHillsInClassification,
                page,
                requestPageSize,
                Url.Action("HillsInClassification", "Walk"),
                maxPageLinks,
                "&OrderBy=" + orderBy,
                "&requestPageSize=" + requestPageSize.ToString());

            int iShowMap = 0;
            List<MapMarker> lstHillMarkers = [];

            foreach (Hill oHill in iqPaginatedHills)
            {
                if (WalkingStick.ValidateGridRef10(oHill.Gridref10))
                {
                    MapMarker oMM = new()
                    {
                        OSMap10 = oHill.Gridref10,
                        popupText = WalkingStick.HillPopup(oHill),
                        numberOfAscents = oHill.NumberOfAscents
                    };
                    lstHillMarkers.Add(oMM);
                    iShowMap = 1;
                }
                else if (WalkingStick.ValidateGridRef6(oHill.Gridref))
                {
                    MapMarker oMM = new()
                    {
                        OSMap10 = WalkingStick.GridrefToGridRef10(oHill.Gridref),
                        popupText = WalkingStick.HillPopup(oHill),
                        numberOfAscents = oHill.NumberOfAscents
                    };
                    if (!string.IsNullOrEmpty(oMM.OSMap10))
                    {
                        lstHillMarkers.Add(oMM);
                        iShowMap = 1;
                    }
                }
            }

            ViewData["ShowMap"] = iShowMap;
            ViewData["HillMarkers"] = lstHillMarkers;

            return View(iqPaginatedHills);
        }

        // -------------------------------------------------------------------------------------
        //  Function: WalksByDate
        //  URL     : /Walk/WalksByDate/OrderBy/{page}
        //  Descr   : Return a list of walks by date, ordered as per the OrderBy parameter
        // --------------------------------------------------------------------------------------
        public IActionResult WalksByDate(string? OrderBy, int page = 1)
        {
            IOrderedQueryable<Walk> iqWalks;

            if (OrderBy == "DateAsc")
            {
                iqWalks = _repository.FindAllWalks().OrderBy(walk => walk.WalkDate);
                ViewData["OrderBy"] = "Date";
                ViewData["OrderAscDesc"] = "Asc";
            }
            else if (OrderBy == "DateDesc")
            {
                iqWalks = _repository.FindAllWalks().OrderByDescending(walk => walk.WalkDate);
                ViewData["OrderBy"] = "Date";
                ViewData["OrderAscDesc"] = "Desc";
            }
            else if (OrderBy == "TitleAsc")
            {
                iqWalks = _repository.FindAllWalks().OrderBy(walk => walk.WalkTitle);
                ViewData["OrderBy"] = "Title";
                ViewData["OrderAscDesc"] = "Asc";
            }
            else if (OrderBy == "TitleDesc")
            {
                iqWalks = _repository.FindAllWalks().OrderByDescending(walk => walk.WalkTitle);
                ViewData["OrderBy"] = "Title";
                ViewData["OrderAscDesc"] = "Desc";
            }
            else if (OrderBy == "AreaAsc")
            {
                iqWalks = _repository.FindAllWalks().OrderBy(walk => walk.WalkAreaName);
                ViewData["OrderBy"] = "Area";
                ViewData["OrderAscDesc"] = "Asc";
            }
            else if (OrderBy == "AreaDesc")
            {
                iqWalks = _repository.FindAllWalks().OrderByDescending(walk => walk.WalkAreaName);
                ViewData["OrderBy"] = "Area";
                ViewData["OrderAscDesc"] = "Desc";
            }
            else if (OrderBy == "LengthAsc")
            {
                iqWalks = _repository.FindAllWalks().OrderBy(walk => walk.CartographicLength);
                ViewData["OrderBy"] = "Length";
                ViewData["OrderAscDesc"] = "Asc";
            }
            else if (OrderBy == "LengthDesc")
            {
                iqWalks = _repository.FindAllWalks().OrderByDescending(walk => walk.CartographicLength);
                ViewData["OrderBy"] = "Length";
                ViewData["OrderAscDesc"] = "Desc";
            }
            else if (OrderBy == "AscentAsc")
            {
                iqWalks = _repository.FindAllWalks().OrderBy(walk => walk.MetresOfAscent);
                ViewData["OrderBy"] = "Ascent";
                ViewData["OrderAscDesc"] = "Asc";
            }
            else if (OrderBy == "AscentDesc")
            {
                iqWalks = _repository.FindAllWalks().OrderByDescending(walk => walk.MetresOfAscent);
                ViewData["OrderBy"] = "Ascent";
                ViewData["OrderAscDesc"] = "Desc";
            }
            else if (OrderBy == "TotalTimeAsc")
            {
                iqWalks = _repository.FindAllWalks().OrderBy(walk => walk.WalkTotalTime);
                ViewData["OrderBy"] = "TotalTime";
                ViewData["OrderAscDesc"] = "Asc";
            }
            else if (OrderBy == "TotalTimeDesc")
            {
                iqWalks = _repository.FindAllWalks().OrderByDescending(walk => walk.WalkTotalTime);
                ViewData["OrderBy"] = "TotalTime";
                ViewData["OrderAscDesc"] = "Desc";
            }
            else if (OrderBy == "MovAvgAsc")
            {
                iqWalks = _repository.FindAllWalks().OrderBy(walk => walk.MovingAverageKmh);
                ViewData["OrderBy"] = "MovAvg";
                ViewData["OrderAscDesc"] = "Asc";
            }
            else if (OrderBy == "MovAvgDesc")
            {
                iqWalks = _repository.FindAllWalks().OrderByDescending(walk => walk.MovingAverageKmh);
                ViewData["OrderBy"] = "MovAvg";
                ViewData["OrderAscDesc"] = "Desc";
            }
            else if (OrderBy == "OvlAvgAsc")
            {
                iqWalks = _repository.FindAllWalks().OrderBy(walk => walk.WalkAverageSpeedKmh);
                ViewData["OrderBy"] = "OvlAvg";
                ViewData["OrderAscDesc"] = "Asc";
            }
            else if (OrderBy == "OvlAvgDesc")
            {
                iqWalks = _repository.FindAllWalks().OrderByDescending(walk => walk.WalkAverageSpeedKmh);
                ViewData["OrderBy"] = "OvlAvg";
                ViewData["OrderAscDesc"] = "Desc";
            }
            else
            {
                iqWalks = _repository.FindAllWalks().OrderBy(walk => walk.WalkDate);
                ViewData["OrderBy"] = "Date";
                ViewData["OrderAscDesc"] = "Desc";
            }

            int pageSize = int.Parse(_configuration["AppSettings:PAGINATION_PAGE_SIZE"] ?? "50");
            int maxPageLinks = int.Parse(_configuration["AppSettings:PAGINATION_MAX_PAGE_LINKS"] ?? "10");

            ViewData["page"] = page;
            ViewData["pagesize"] = pageSize;
            ViewData["StartWalkNumber"] = ((page - 1) * pageSize) + 1;

            var iqPaginatedWalks = new PaginatedListMVC<Walk>(
                iqWalks,
                page,
                pageSize,
                Url.Action("WalksByDate", "Walk", new { OrderBy = $"{ViewData["OrderBy"]}{ViewData["OrderAscDesc"]}" }),
                maxPageLinks,
                "",
                "");

            return View(iqPaginatedWalks);
        }

        // -------------------------------------------------------------------------------------
        //  Function: Details(Walk ID)
        //  URL     : /Walk/Details/{WalkID}
        //  Descr   : Show details for a single walk including map, GPX track/route, ascents, markers, and images
        // --------------------------------------------------------------------------------------
        public IActionResult Details(int? id)
        {
            if (!id.HasValue)
            {
                return RedirectToAction("Index");
            }

            int walkId = id.Value;
            int iShowMap = 0;

            Walk oWalk = _repository.GetWalkDetails(walkId);
            if (oWalk == null)
            {
                return RedirectToAction("Index");
            }

            string strTotalTime = WalkingStick.ConvertTotalTimeToString(oWalk.WalkTotalTime, false);
            ViewData["TotalTime"] = strTotalTime;

            // WalkAssociatedFileName already starts with "Content/images/...", so pass the wwwroot base path:
            string webRootDir = (Directory.GetParent(GetImagesRootPath())?.Parent?.FullName ?? _env.WebRootPath)
                .Replace("\\", "/") + "/";

            string imagesRootDir = GetImagesRootPath().Replace("\\", "/") + "/";

            // ---If there is a GPX track file for this walk, read it from file for Leaflet---
            var oGPXs = oWalk.Walk_AssociatedFiles.Where(w => w.WalkAssociatedFileType == "GPX File").ToList();
            if (oGPXs.Count > 0)
            {
                List<Trackpoint> lstTrackpoints = [];
                foreach (Walk_AssociatedFile waf in oGPXs)
                {
                    string relPath = waf.WalkAssociatedFileName.Replace("\\", "/");
                    if (relPath.StartsWith("Content/images/", StringComparison.OrdinalIgnoreCase))
                    {
                        relPath = relPath.Substring("Content/images/".Length);
                    }
                    lstTrackpoints = WalkingStick.LoadTrackFromGPXFile(relPath.TrimStart('/'), imagesRootDir);
                }

                if (lstTrackpoints.Count > 0)
                {
                    ViewData["TrackPoints"] = lstTrackpoints;
                    iShowMap = 1;
                }
            }

            // ---If there is a GPX route file for this walk, read it from file for Leaflet---
            var oRouteGPXs = oWalk.Walk_AssociatedFiles.Where(w => w.WalkAssociatedFileType == "GPX File with Route").ToList();
            if (oRouteGPXs.Count > 0)
            {
                List<Trackpoint> lstTrackpoints = [];
                foreach (Walk_AssociatedFile waf in oRouteGPXs)
                {
                    string relPath = waf.WalkAssociatedFileName.Replace("\\", "/");
                    if (relPath.StartsWith("Content/images/", StringComparison.OrdinalIgnoreCase))
                    {
                        relPath = relPath.Substring("Content/images/".Length);
                    }
                    lstTrackpoints = WalkingStick.LoadRouteFromGPXFile(relPath.TrimStart('/'), imagesRootDir);
                }

                if (lstTrackpoints.Count > 0)
                {
                    ViewData["RouteWaypoints"] = lstTrackpoints;
                    iShowMap = 1;
                }
            }

            // ----Prepare map markers for the ascents------------------
            List<MapMarker> lstAscentMarkers = [];
            foreach (HillAscent oHillAscent in oWalk.HillAscent)
            {
                var hill = oHillAscent.HillnumberNavigation;
                if (hill != null && hill.Metres != 0 && hill.Xcoord != null && hill.Ycoord != null &&
                    hill.Latitude.HasValue && hill.Longitude.HasValue)
                {
                    MapMarker oMM = new()
                    {
                        elevation = hill.Metres,
                        latitude = (double)hill.Latitude.Value,
                        longtitude = (double)hill.Longitude.Value,
                        popupText = WalkingStick.HillAscentMarkerPopup(oHillAscent)
                    };
                    lstAscentMarkers.Add(oMM);
                    iShowMap = 1;
                }
            }

            // ----Call utility function to get description of ascent number------------------
            if (oWalk.HillAscent != null && oWalk.HillAscent.Count > 0)
            {
                string strAscentNumber = WalkingStick.HillAscentNumber(
                    oWalk.HillAscent.ElementAt(0).HillnumberNavigation.HillAscent.ToList(),
                    oWalk.WalkDate);
                ViewData["AscentNumber"] = strAscentNumber;
            }

            // ----Prepare data about marker observations associated with the walk------------
            List<MapMarker> lstMarkerMarkers = [];
            foreach (Marker_Observation oMO in oWalk.Marker_Observation)
            {
                if (!string.IsNullOrWhiteSpace(oMO.Marker?.GpsReference))
                {
                    MapMarker oMM = new()
                    {
                        OSMap10 = oMO.Marker.GpsReference,
                        popupText = WalkingStick.MarkerObservationPopup(oMO, false)
                    };
                    lstMarkerMarkers.Add(oMM);
                    iShowMap = 1;
                }
                else if (oMO.Marker?.HillnumberNavigation != null &&
                         !string.IsNullOrWhiteSpace(oMO.Marker.HillnumberNavigation.Gridref10))
                {
                    MapMarker oMM = new()
                    {
                        OSMap10 = oMO.Marker.HillnumberNavigation.Gridref10,
                        popupText = WalkingStick.MarkerObservationPopup(oMO, false)
                    };
                    lstMarkerMarkers.Add(oMM);
                    iShowMap = 1;
                }
                else if (oMO.Marker?.HillnumberNavigation != null &&
                         !string.IsNullOrWhiteSpace(oMO.Marker.HillnumberNavigation.Gridref))
                {
                    MapMarker oMM = new()
                    {
                        OSMap10 = WalkingStick.GridrefToGridRef10(oMO.Marker.HillnumberNavigation.Gridref),
                        popupText = WalkingStick.MarkerObservationPopup(oMO, true)
                    };
                    lstMarkerMarkers.Add(oMM);
                    iShowMap = 1;
                }
            }

            ViewData["MarkerMarkers"] = lstMarkerMarkers;
            ViewData["AscentMarkers"] = lstAscentMarkers;
            ViewData["ShowMap"] = iShowMap;

            return View(oWalk);
        }


        /// <summary>
        /// Edit Walk (GET)
        /// </summary>
        [HttpGet]
        public IActionResult Edit(int id)
        {
            Walk oWalk = _repository.GetWalkDetails(id);
            if (oWalk == null)
            {
                return RedirectToAction("Index");
            }

            var oAssociatedFileTypes = _repository.GetAssociatedFileTypes();
            var oAuxilliaryFiles = _repository.GetWalkAuxilliaryFiles(id);
            var oWalkTypes = _repository.GetWalkTypes();
            var oWalkMarkers = _repository.GetMarkersCreatedOnWalk(id);

            ViewBag.WalkTypes = new SelectList(oWalkTypes, "WalkTypeString", "WalkTypeString", oWalk.WalkType);
            ViewBag.Associated_File_Types = new SelectList(oAssociatedFileTypes, "WalkAssociatedFileType", "WalkAssociatedFileType");
            ViewData["Model"] = oWalk;
            ViewBag.Auxilliary_Files = oAuxilliaryFiles.ToList();
            ViewData["WalkMarkersAlreadyCreated"] = oWalkMarkers;

            if (oWalk.WalkTotalTime.HasValue)
            {
                ViewBag.WalkHours = oWalk.WalkTotalTime.Value / 60;
                ViewBag.WalkMinutes = oWalk.WalkTotalTime.Value % 60;
            }
            else
            {
                ViewBag.WalkHours = 0;
                ViewBag.WalkMinutes = 0;
            }

            ViewBag.PreviousUrl = Request.Headers.Referer.ToString();

            return View(oWalk);
        }

        // -------------------------------------------------------------------------------------
        //  Function: Edit  (POST)
        //  URL     : /Walk/Edit/Id
        //  Descr   : Update walk details and redirect back
        // --------------------------------------------------------------------------------------
        [HttpPost]
        public IActionResult Edit(int id, IFormCollection formValues)
        {
            Walk oWalk = _repository.GetWalkDetails(id);
            string webRootWithSlash = _env.WebRootPath + Path.DirectorySeparatorChar;

            _repository.UpdateWalkDetails(oWalk, Request.Form.ToNameValueCollection(), webRootWithSlash);

            string previousUrl = formValues["previousUrl"].ToString();
            if (!string.IsNullOrEmpty(previousUrl))
            {
                return Redirect(previousUrl);
            }

            return RedirectToAction("Details", new { id });
        }

        // -------------------------------------------------------------------------------------
        //  Function: CreateAuto  (GET)
        //  URL     : /Walk/CreateAuto
        //  Descr   : Create Walk form
        // --------------------------------------------------------------------------------------
        [HttpGet]
        public IActionResult CreateAuto()
        {
            Walk oWalk = new();
            var oAssociatedFileTypes = _repository.GetAssociatedFileTypes();
            var oWalkTypes = _repository.GetWalkTypes();

            ViewData["WalkTypes"] = new SelectList(oWalkTypes, "WalkTypeString", "WalkTypeString");
            ViewData["Associated_File_Types"] = new SelectList(oAssociatedFileTypes, "WalkAssociatedFileType", "WalkAssociatedFileType").ToList();
            ViewData["Model"] = oWalk;

            return View();
        }

        // -------------------------------------------------------------------------------------
        //  Function: CreateAuto  (POST)
        //  URL     : /Walk/CreateAuto
        //  Descr   : Create Walk form
        // --------------------------------------------------------------------------------------
        [HttpPost]
        public IActionResult CreateAuto(Walk walk)
        {
            var formNvc = Request.Form.ToNameValueCollection();

            Walk oWalk = new();
            WalkingStick.FillWalkFromFormVariables(ref oWalk, formNvc);
            int iWalkID = _repository.AddWalk(oWalk);

            // ---Add hill ascents-----------------
            List<HillAscent> arHillAscents = WalkingStick.FillHillAscentsFromFormVariables(iWalkID, formNvc);
            _repository.AddWalkSummitsVisited(arHillAscents);

            string destRelDir = (Request.Form["walkimages_destinationdir"].ToString() ?? "").Trim().TrimStart('/', '\\');
            string strDestinationDir = Path.Combine(_env.WebRootPath, "Content", "images", destRelDir) + Path.DirectorySeparatorChar;
            string strImageNamePrefix = Request.Form["walkfiles_nameprefix"].ToString();

            short shCanvasWidth = 1454;
            short shCanvasHeight = 655;

            ImageResizer imgResizer = new(
                Request.Form["walkimages_sourcedir"].ToString(),
                strDestinationDir,
                strImageNamePrefix,
                shCanvasWidth,
                shCanvasHeight)
            {
                WalkTitle = Request.Form["WalkTitle"].ToString()
            };
            imgResizer.ResizeImagesInDirectory();

            string imagesRootUrlPath = GetImagesRootPath().Replace("\\", "/") + "/";
            List<Walk_AssociatedFile> arWalkAssociatedFiles = WalkingStick.FillWalkAssociatedFilesUsingNameTemplate(
                iWalkID,
                formNvc,
                imagesRootUrlPath);

            _repository.AddWalkAssociatedFiles(arWalkAssociatedFiles);

            // ---Redirect to the newly created walk to continue editing
            return RedirectToAction("Edit", new { id = iWalkID });
        }

        #region "AJAX actions"

        // -----------------------------------------------------------------------------------------------------
        //  CreateMarker
        //  Server side of AJAX call, using JSON as data format, to insert a new marker.
        // -----------------------------------------------------------------------------------------------------
        public JsonResult CreateMarker(string mtitle, string mdesc, string mdate, int mhillid = 0, string mgps = "", int mwalkid = 0)
        {
            var oNewMarker = new Marker
            {
                MarkerTitle = mtitle,
                LocationDescription = mdesc,
                DateLeft = DateTime.TryParse($"{mdate} 00:00:00", out DateTime parsedDate) ? parsedDate : DateTime.Now,
                GpsReference = mgps,
                Status = "Left - Not yet found again"
            };

            if (mhillid != 0)
            {
                oNewMarker.Hillnumber = (short)mhillid;
            }

            if (mwalkid != 0)
            {
                oNewMarker.WalkId = mwalkid;
            }

            _repository.CreateMarker(oNewMarker);

            return Json(new { markerid = oNewMarker.MarkerId });
        }

        // ------------------------------------------------------------------------------------------------
        //  MarkerSuggestions
        //  Used as the AJAX server side for an autocomplete function on a client side textbox
        // ------------------------------------------------------------------------------------------------
        public JsonResult MarkerSuggestions(string term)
        {
            List<AutocompleteSuggestionOption> markeroptions = [];
            var iqMarkers = _repository.FindMarkersByNameLike(term);

            foreach (Marker item in iqMarkers)
            {
                string formatted = WalkingStick.FormatMarkerAsLine(item) + "|" + item.MarkerId.ToString().Trim();
                markeroptions.Add(new AutocompleteSuggestionOption
                {
                    label = formatted,
                    value = formatted
                });
            }

            return Json(markeroptions);
        }

        // ------------------------------------------------------------------------------------------------
        //  WalkSuggestions
        //  Used as the AJAX server side for an autocomplete function on a client side textbox - Create Marker
        // ------------------------------------------------------------------------------------------------
        public JsonResult WalkSuggestions(string term)
        {
            var iqWalks = _repository.FindWalksByTitleLike(term);

            List<AutocompleteSuggestionOption> suggestedWalks = [];
            foreach (Walk oWalk in iqWalks)
            {
                var walkTitle = WalkingStick.FormatWalkAsLine(oWalk);
                suggestedWalks.Add(new AutocompleteSuggestionOption
                {
                    label = walkTitle,
                    value = walkTitle + " | " + oWalk.WalkId
                });
            }

            return Json(suggestedWalks);
        }

        public JsonResult CheckFileInWebrootJSON(string imagepath)
        {
            string strFullPathToFile = Path.Combine(_env.WebRootPath, "Content", "images", imagepath.TrimStart('/', '\\'));
            bool bIsInPath = System.IO.File.Exists(strFullPathToFile);

            return Json(new { isinpath = bIsInPath.ToString() });
        }

        /// <summary>
        /// Checks the directory in the web root which will hold the walk files
        /// </summary>
        public JsonResult CreateAutoCheckDestinationDir(string relativedir)
        {
            string strFullPathDestDir = Path.Combine(_env.WebRootPath, "Content", "images", relativedir.Trim().TrimStart('/', '\\'));

            bool bIsInPath = Directory.Exists(strFullPathDestDir);
            if (!bIsInPath)
            {
                return Json(new { error = "The directory could not be found or does not exist in the website root. Did you paste in a full path rather than the relative path?" });
            }

            return Json(new { error = "" });
        }

        /// <summary>
        /// Checks the directory in the web root which will hold the walk files to see if there are
        /// any files matching the specified name prefix
        /// </summary>
        public JsonResult CreateAutoCheckNamePrefix(string relativedir, string nameprefix)
        {
            string strFullPathDestDir = Path.Combine(_env.WebRootPath, "Content", "images", relativedir.Trim().TrimStart('/', '\\'));

            string[] filesindir;
            try
            {
                filesindir = Directory.GetFiles(strFullPathDestDir, nameprefix + "*");
            }
            catch (Exception e)
            {
                return Json(new { error = "An error occurred when checking destination directory" + e.Message });
            }

            if (filesindir.Length == 0)
            {
                return Json(new { warning = "No files matching the name prefix were found in the destination directory. Have you forgotten the GPX file?" });
            }

            return Json(new { error = "" });
        }

        /// <summary>
        /// Checks the directory which holds the source image files to be prepared for the web.
        /// </summary>
        public JsonResult CreateAutoCheckImageSourceFiles(string absolutedir)
        {
            if (!Directory.Exists(absolutedir))
            {
                return Json(new { error = "The image source directory could not be found or does not exist." });
            }

            string[] filesindir;
            try
            {
                filesindir = Directory.GetFiles(absolutedir, "*");
            }
            catch (Exception e)
            {
                return Json(new { error = "An error occurred when checking image source directory: " + e.Message });
            }

            if (filesindir.Length == 0)
            {
                return Json(new { error = "No image source files were found in the source directory." });
            }

            return Json(new { error = "" });
        }

        /// <summary>
        /// Called from Create walk and Edit walk jQuery UI autocomplete widget
        /// </summary>
        public JsonResult WalkAreaSuggestions(string term, string options = "")
        {
            var iqWalkAreas = _repository.FindWalkAreasByNameLike(term);
            List<AutocompleteSuggestionOption> areaoptions = [];

            foreach (Area item in iqWalkAreas)
            {
                areaoptions.Add(new AutocompleteSuggestionOption
                {
                    label = WalkingStick.FormatWalkAreaAsLine(item),
                    value = WalkingStick.FormatWalkAreaAsLine(item) + " | " + item.Arearef
                });
            }

            return Json(areaoptions);
        }

        // ------------------------------------------------------------------------------------------------
        //  CheckImages
        //  Used as the AJAX server side to check that images are present in specified directory
        // ------------------------------------------------------------------------------------------------
        public JsonResult CheckImages(string imagepath, string options = "")
        {
            bool isAtWork = _appState.UsageLocation == WalkingConstants.AT_WORK;

            imagepath = imagepath.Replace("\\", "/");
            int iLoc = imagepath.LastIndexOf("/", StringComparison.Ordinal);
            if (iLoc < 0)
            {
                iLoc = 0;
            }

            string strPath = imagepath.Substring(0, iLoc);
            string strRootPath = GetImagesRootPath().Replace("\\", "/") + "/";

            if (!WalkingStick.DetermineIfDirectoryExists(strRootPath + strPath))
            {
                ViewData["checkresults"] = "{\"Error\" | \"Directory Not Found.\"}";
                return Json(new { Error = "Directory [" + strRootPath + strPath + "] Not Found." });
            }

            string filePrefix = imagepath.Substring(iLoc + 1, imagepath.Length - iLoc - 1);
            var oResults = WalkingStick.CheckFilesInDirectory(
                Url.Content("~/"),
                strPath,
                filePrefix,
                ref strRootPath,
                isAtWork);

            return Json(oResults);
        }

        /// <summary>
        /// Used to populate hill name suggestion text boxes.
        /// </summary>
        public JsonResult HillSuggestions(string term, string areaid = "")
        {
            List<AutocompleteSuggestionOption> hillsuggestions = [];

            if (string.IsNullOrWhiteSpace(term) || term.Trim().Length < 2)
            {
                return Json(hillsuggestions);
            }

            var matchingHills = _repository.FindHillsByNameLike(term)
                                           .OrderBy(h => h.Hillname)
                                           .Take(25)
                                           .ToList();

            foreach (Hill item in matchingHills)
            {
                var optionlabel = WalkingStick.FormatHillSummaryAsLine(item);
                var optionvalue = optionlabel + "|" + item.Hillnumber;

                hillsuggestions.Add(new AutocompleteSuggestionOption { label = optionlabel, value = optionvalue });
            }

            return Json(hillsuggestions);
        }

        /// <summary>
        /// Name: _HillsInMapBounds
        /// Desc: Query hills inside map bounds and return JSON markers
        /// </summary>
        public JsonResult _HillsInMapBounds(string neLat, string neLng, string swLat, string swLng)
        {
            if (!float.TryParse(neLat, out float fNeLat) ||
                !float.TryParse(neLng, out float fNeLng) ||
                !float.TryParse(swLat, out float fSwLat) ||
                !float.TryParse(swLng, out float fSwLng))
            {
                return Json("Error occurred: invalid lat/long format of new map bounds.");
            }

            LatitudeLongitude swLatLng = new(fSwLat, fSwLng);
            LatitudeLongitude neLatLng = new(fNeLat, fNeLng);

            Cartesian cartesian = GeoUK.Convert.ToCartesian(new Wgs84(), swLatLng);
            Cartesian bngCartesian = Transform.Etrs89ToOsgb36(cartesian);
            EastingNorthing swBoundsPoint = GeoUK.Convert.ToEastingNorthing(new Airy1830(), new BritishNationalGrid(), bngCartesian);

            cartesian = GeoUK.Convert.ToCartesian(new Wgs84(), neLatLng);
            bngCartesian = Transform.Etrs89ToOsgb36(cartesian);
            EastingNorthing neBoundsPoint = GeoUK.Convert.ToEastingNorthing(new Airy1830(), new BritishNationalGrid(), bngCartesian);

            IEnumerable<Hill> ieHillsWithinBounds = _repository.GetAllHillsWithinBounds(swBoundsPoint, neBoundsPoint);
            string authority = $"{Request.Scheme}://{Request.Host}";

            List<MapMarker> hillsInMapBounds = WalkingStick.SelectHillsInMapBounds(
                ieHillsWithinBounds, fNeLat, fNeLng, fSwLat, fSwLng, authority);

            return Json(new { hillsinbounds = hillsInMapBounds.ToList() });
        }

        /// <summary>
        /// Name: _HillsInClassInBounds
        /// Desc: Given map bounds and classification URL path, return matching hill markers
        /// </summary>
        public JsonResult _HillsInClassInBounds(string urlpath, string neLat, string neLng, string swLat, string swLng)
        {
            if (!float.TryParse(neLat, out float fNeLat) ||
                !float.TryParse(neLng, out float fNeLng) ||
                !float.TryParse(swLat, out float fSwLat) ||
                !float.TryParse(swLng, out float fSwLng))
            {
                return Json("Error occurred: invalid lat/long format of new map bounds.");
            }

            string hillclass;
            try
            {
                int iLocLastSlash = urlpath.LastIndexOf('/');
                hillclass = urlpath.Substring(iLocLastSlash + 1, urlpath.Length - iLocLastSlash - 1);
            }
            catch (Exception e)
            {
                return Json("Error occurred when getting the hill class: " + e.Message);
            }

            LatitudeLongitude swLatLng = new(fSwLat, fSwLng);
            LatitudeLongitude neLatLng = new(fNeLat, fNeLng);

            Cartesian cartesian = GeoUK.Convert.ToCartesian(new Wgs84(), swLatLng);
            Cartesian bngCartesian = Transform.Etrs89ToOsgb36(cartesian);
            EastingNorthing swBoundsPoint = GeoUK.Convert.ToEastingNorthing(new Airy1830(), new BritishNationalGrid(), bngCartesian);

            cartesian = GeoUK.Convert.ToCartesian(new Wgs84(), neLatLng);
            bngCartesian = Transform.Etrs89ToOsgb36(cartesian);
            EastingNorthing neBoundsPoint = GeoUK.Convert.ToEastingNorthing(new Airy1830(), new BritishNationalGrid(), bngCartesian);

            IEnumerable<Hill> ieHillsInClassWithinBounds = _repository.GetHillsInBoundsByClassification(hillclass, swBoundsPoint, neBoundsPoint);
            string authority = $"{Request.Scheme}://{Request.Host}";

            List<MapMarker> hillsInMapBounds = WalkingStick.SelectHillsInMapBounds(
                ieHillsInClassWithinBounds, fNeLat, fNeLng, fSwLat, fSwLng, authority);

            return Json(new { hillsinbounds = hillsInMapBounds.ToList() });
        }
        #endregion
    }
}
