using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

using MyMVCAppCore.Extensions;
using MyMVCAppCore.ViewModels;
using MyMVCApp.DALEF;
using MyMVCApp.DALEF.Entities;
using MyMVCApp.DALEF.Interfaces;
using MyMVCApp.Model;


namespace MyMVCAppCore.Controllers
{
    public class MarkerController : Controller
    {
        private const int MARKERS_PAGE_SIZE = 50;
        private const int MAX_PAGINATION_LINKS = 10;

        private readonly IWalkingRepository _repository;
        private readonly IConfiguration _configuration;

        public MarkerController(IWalkingRepository repository, IConfiguration configuration)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        // GET: /Marker/
        public IActionResult Index(string orderBy, int page = 1)
        {
            IQueryable<Marker> iqMarkers;
            int iShowMap = 0;

            if (orderBy == "DateAsc")
            {
                iqMarkers = _repository.FindAllMarkers().OrderBy(marker => marker.DateLeft).ThenBy(marker => marker.MarkerTitle);
                ViewData["OrderBy"] = "Date";
                ViewData["OrderAscDesc"] = "Asc";
            }
            else if (orderBy == "DateDesc")
            {
                iqMarkers = _repository.FindAllMarkers().OrderByDescending(marker => marker.DateLeft).ThenByDescending(marker => marker.MarkerTitle);
                ViewData["OrderBy"] = "Date";
                ViewData["OrderAscDesc"] = "Desc";
            }
            else if (orderBy == "TitleAsc")
            {
                iqMarkers = _repository.FindAllMarkers().OrderBy(marker => marker.MarkerTitle).ThenBy(marker => marker.DateLeft);
                ViewData["OrderBy"] = "Title";
                ViewData["OrderAscDesc"] = "Asc";
            }
            else if (orderBy == "TitleDesc")
            {
                iqMarkers = _repository.FindAllMarkers().OrderByDescending(marker => marker.MarkerTitle).ThenByDescending(marker => marker.DateLeft);
                ViewData["OrderBy"] = "Title";
                ViewData["OrderAscDesc"] = "Desc";
            }
            else if (orderBy == "StatusAsc")
            {
                iqMarkers = _repository.FindAllMarkers().OrderBy(marker => marker.Status).ThenBy(marker => marker.DateLeft);
                ViewData["OrderBy"] = "Status";
                ViewData["OrderAscDesc"] = "Asc";
            }
            else if (orderBy == "StatusDesc")
            {
                iqMarkers = _repository.FindAllMarkers().OrderByDescending(marker => marker.Status).ThenByDescending(marker => marker.DateLeft);
                ViewData["OrderBy"] = "Status";
                ViewData["OrderAscDesc"] = "Desc";
            }
            else if (orderBy == "WalkAsc")
            {
                iqMarkers = _repository.FindAllMarkers().OrderBy(marker => marker.Walk.WalkTitle).ThenBy(marker => marker.DateLeft);
                ViewData["OrderBy"] = "Walk";
                ViewData["OrderAscDesc"] = "Asc";
            }
            else if (orderBy == "WalkDesc")
            {
                iqMarkers = _repository.FindAllMarkers().OrderByDescending(marker => marker.Walk.WalkTitle).ThenByDescending(marker => marker.DateLeft);
                ViewData["OrderBy"] = "Walk";
                ViewData["OrderAscDesc"] = "Desc";
            }
            else if (orderBy == "WalkAreaAsc")
            {
                iqMarkers = _repository.FindAllMarkers().OrderBy(marker => marker.Walk.WalkAreaNameNavigation.Areaname).ThenBy(marker => marker.DateLeft);
                ViewData["OrderBy"] = "WalkArea";
                ViewData["OrderAscDesc"] = "Asc";
            }
            else if (orderBy == "WalkAreaDesc")
            {
                iqMarkers = _repository.FindAllMarkers().OrderByDescending(marker => marker.Walk.WalkAreaNameNavigation.Areaname).ThenByDescending(marker => marker.DateLeft);
                ViewData["OrderBy"] = "WalkArea";
                ViewData["OrderAscDesc"] = "Desc";
            }
            else
            {
                ViewData["OrderBy"] = "Date";
                ViewData["OrderAscDesc"] = "Desc";
                iqMarkers = _repository.FindAllMarkers().OrderByDescending(marker => marker.DateLeft).ThenByDescending(marker => marker.MarkerTitle);
            }

            var iqPaginatedMarkers = new PaginatedListMVC<Marker>(
                iqMarkers,
                page,
                MARKERS_PAGE_SIZE,
                Url.Action("Index", "Marker", new { OrderBy = ViewData["OrderBy"]?.ToString() + ViewData["OrderAscDesc"]?.ToString() }),
                MAX_PAGINATION_LINKS,
                "",
                "");

            string appPath = Request.PathBase.HasValue ? Request.PathBase.Value : "/";
            List<MapMarker> lstMarkerMarkers = new();

            foreach (Marker oMarker in iqPaginatedMarkers)
            {
                if (!string.IsNullOrWhiteSpace(oMarker.GpsReference))
                {
                    MapMarker oMM = new()
                    {
                        OSMap10 = oMarker.GpsReference,
                        popupText = WalkingStick.MarkerPopup(oMarker, appPath)
                    };
                    lstMarkerMarkers.Add(oMM);
                    iShowMap = 1;
                }
            }

            ViewData["ShowMap"] = iShowMap;
            ViewData["MarkerMarkers"] = lstMarkerMarkers;
            return View(iqPaginatedMarkers);
        }

        public IActionResult Create()
        {
            var oMarker = new Marker();

            var oMarkerStatusii = _repository.GetAllMarkerStatusOptions().AsEnumerable();
            ViewData["MarkerStatusii"] = new SelectList(oMarkerStatusii, "Marker_Status1", "Marker_Status1");
            ViewData["Model"] = oMarker;

            return View();
        }

        [HttpPost]
        public IActionResult Create(Marker oFormMarker)
        {
            Marker oNewMarker = WalkingStick.FillMarkerFromFormVariables(oFormMarker, Request.Form.ToNameValueCollection());
            _repository.CreateMarker(oNewMarker);

            var oMarkerStatusii = _repository.GetAllMarkerStatusOptions().AsEnumerable();
            ViewData["MarkerStatusii"] = new SelectList(oMarkerStatusii, "Marker_Status1", "Marker_Status1");

            return RedirectToAction("Index");
        }
        public IActionResult Details(int? id)
        {
            int markerId = id ?? 0;

            if (!id.HasValue)
            {
                return RedirectToAction("Index");
            }

            ViewData["AT_WORK"] = _configuration["AppSettings:atwork"];
            int iShowMap = 0;

            List<MapMarker> lstMarkerMarkers = [];

            var oMarker = _repository.GetMarkerDetails(markerId);
            if (oMarker == null)
            {
                return RedirectToAction("Index");
            }

            string authority = $"{Request.Scheme}://{Request.Host}";

            if (!string.IsNullOrWhiteSpace(oMarker.GpsReference))
            {
                MapMarker oMM = new()
                {
                    OSMap10 = oMarker.GpsReference,
                    popupText = WalkingStick.MarkerPopup(oMarker, authority)
                };
                lstMarkerMarkers.Add(oMM);
                iShowMap = 1;
            }
            else if (oMarker.HillnumberNavigation != null &&
                    (!string.IsNullOrWhiteSpace(oMarker.HillnumberNavigation.Gridref10) ||
                     !string.IsNullOrWhiteSpace(oMarker.HillnumberNavigation.Gridref)))
            {
                MapMarker oMM = new()
                {
                    OSMap10 = WalkingStick.FivePacesEastFromSummit(oMarker.HillnumberNavigation),
                    popupText = WalkingStick.MarkerPopup(oMarker, authority),
                    latitude = (double)(oMarker.HillnumberNavigation.Latitude ?? 0),
                    longtitude = (double)(oMarker.HillnumberNavigation.Longitude ?? 0)
                };

                lstMarkerMarkers.Add(oMM);
                iShowMap = 1;
            }

            ViewData["ShowMap"] = iShowMap;
            ViewData["MarkerMarkers"] = lstMarkerMarkers;

            return View(oMarker);
        }

        public JsonResult _MarkersInMapBounds(string neLat, string neLng, string swLat, string swLng)
        {
            if (!float.TryParse(neLat, out float fNeLat) ||
                !float.TryParse(neLng, out float fNeLng) ||
                !float.TryParse(swLat, out float fSwLat) ||
                !float.TryParse(swLng, out float fSwLng))
            {
                return Json("Error occurred: invalid lat/long format of new map bounds.");
            }

            IEnumerable<Marker> ieMarkersWithLocation = _repository.GetAllMarkersWithLocation();
            string authority = $"{Request.Scheme}://{Request.Host}";

            List<MapMarker> markersInMapBounds = WalkingStick.SelectMarkersInMapBounds(
                ieMarkersWithLocation, fNeLat, fNeLng, fSwLat, fSwLng, authority);

            // Preserve PascalCase property names (e.g., OSMap10) to match existing Leaflet JS
            return Json(
                new { markersinbounds = markersInMapBounds.ToList() },
                new System.Text.Json.JsonSerializerOptions { PropertyNamingPolicy = null });
        }

        public IActionResult Edit(int id)
        {
            Marker oMarker = _repository.GetMarkerDetails(id);

            var markerStatii = _repository.GetAllMarkerStatusOptions().AsEnumerable();

            ViewData["Marker_Status"] = markerStatii;
            ViewBag.PreviousUrl = Request.Headers["Referer"].ToString();

            return View(oMarker);
        }

        [HttpPost]
        public IActionResult Edit(int id, IFormCollection formCollection)
        {
            if (formCollection == null)
            {
                return RedirectToAction("Index");
            }

            try
            {
                Marker oMarker = _repository.GetMarkerDetails(id);
                _repository.UpdateMarkerDetails(oMarker, Request.Form.ToNameValueCollection());

                string previousUrl = formCollection["previousUrl"].ToString();
                if (!string.IsNullOrEmpty(previousUrl))
                {
                    return Redirect(previousUrl);
                }

                return RedirectToAction("Details", new { id });
            }
            catch (Exception)
            {
                return View();
            }
        }
    }
}
