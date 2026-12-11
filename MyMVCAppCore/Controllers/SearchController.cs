
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

using MyMVCAppCore.Extensions;
using MyMVCAppCore.ViewModels; 
using MyMVCApp.DALEF.Entities;
using MyMVCApp.DALEF.Interfaces;
using MyMVCApp.DALEF;
using MyMVCAppCS.Models;

namespace MyMVCAppCore.Controllers
{
    public class SearchController : Controller
    {
        private readonly IWalkingRepository _repository;
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;

        public SearchController(
            IWalkingRepository repository,
            IWebHostEnvironment env,
            IConfiguration configuration)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _env = env ?? throw new ArgumentNullException(nameof(env));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
        }

        private string GetImagesRootPath()
        {
            string configuredPath = _configuration["AppSettings:ImagesRootPath"] ?? "";
            if (!string.IsNullOrWhiteSpace(configuredPath))
            {
                return configuredPath.TrimEnd('/', '\\');
            }
            return Path.Combine(_env.WebRootPath, "Content", "images");
        }

        // GET: /Search/
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult WalkSearch()
        {
            var searchViewModel = new WalkSearchViewModel();
            return View(searchViewModel);
        }

        [HttpPost]
        public IActionResult WalkSearch(WalkSearchViewModel searchViewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(searchViewModel);
            }

            List<Walk> allWalks = [.. _repository.FindAllWalks()];

            var walkSearchEngine = new WalkSearchEngine(new WalkSelector());
            WalkSearchResults searchResults = walkSearchEngine.PerformSearch(allWalks, Request.Form.ToNameValueCollection());

            searchViewModel.WalksFound = [.. searchResults.WalksFound];

            searchViewModel.SearchSummary = searchResults.SearchSummary;
            searchViewModel.WalkResultsAvailable = true;

            return View(searchViewModel);
        }

        [HttpGet]
        public IActionResult ImageSearch()
        {
            var imageSearchViewModel = new ImageSearchViewModel();
            return View(imageSearchViewModel);
        }

        [HttpPost]
        public IActionResult ImageSearch(ImageSearchViewModel imageSearchViewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(imageSearchViewModel);
            }

            var imageSearchEngine = new ImageSearchEngine(new ImageSelector());

            ViewBag.ImagesDirectory = Path.Combine(_env.WebRootPath, "Content", "images") + Path.DirectorySeparatorChar;
            ViewBag.ApplicationRoot = Url.Content("~/");

            List<Walk_AssociatedFile> allImages;
            if (!string.IsNullOrEmpty(Request.Form["SearchImageCaption"]))
            {
                allImages = [.. _repository.GetAllImagesWithCaptions()];
            }
            else
            {
                allImages = [.. _repository.GetAllImages()];
            }

            ImageSearchResults searchResults = imageSearchEngine.PerformSearch(allImages, Request.Form.ToNameValueCollection());

            imageSearchViewModel.ImageResultsAvailable = true;
            imageSearchViewModel.ImagesFound = [.. searchResults.ImagesFound];
            imageSearchViewModel.SearchSummary = searchResults.SearchSummary;

            return View(imageSearchViewModel);
        }
        public IActionResult MarkerSearch()
        {
            var searchViewModel = new MarkerSearchViewModel();
            return View(searchViewModel);
        }

        [HttpPost]
        public IActionResult MarkerSearch(MarkerSearchViewModel searchViewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(searchViewModel);
            }

            List<Marker> allMarkers = [.. _repository.FindAllMarkers()];

            var markerSearchEngine = new MarkerSearchEngine(new MarkerSelector());
            MarkerSearchResults searchResults = markerSearchEngine.PerformSearch(allMarkers, Request.Form.ToNameValueCollection());

            searchViewModel.MarkersFound = [.. searchResults.MarkersFound];
            searchViewModel.SearchSummary = searchResults.SearchSummary;
            searchViewModel.MarkerResultsAvailable = true;

            int iShowMap = 0;
            string authority = $"{Request.Scheme}://{Request.Host}";

            List<MapMarker> lstMarkerMarkers = [];
            foreach (Marker oMarker in searchViewModel.MarkersFound)
            {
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
                        popupText = WalkingStick.MarkerPopup(oMarker, authority)
                    };
                    lstMarkerMarkers.Add(oMM);
                    iShowMap = 1;
                }
            }

            ViewData["ShowMap"] = iShowMap;
            ViewData["MarkerMarkers"] = lstMarkerMarkers;

            return View(searchViewModel);
        }

        public IActionResult HillSearch()
        {
            ViewData["OrderResultsBy"] = "Name";
            ViewData["OrderResultsByAscDesc"] = "Asc";

            var searchViewModel = new HillSearchViewModel(_repository.GetAllHillClassifications(), _repository.GetAllWalkingAreas());
            return View(searchViewModel);
        }

        [HttpPost]
        public IActionResult HillSearch(HillSearchViewModel searchViewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(searchViewModel);
            }

            searchViewModel.HillsFound = [.. _repository.HillSearch(Request.Form.ToNameValueCollection())];
            searchViewModel.SearchSummary = "This will be the search summary";
            searchViewModel.HillResultsAvailable = true;

            // Populate sort state for the results table headers
            ViewData["OrderResultsBy"] = string.IsNullOrWhiteSpace(searchViewModel.OrderBy) ? "Name" : searchViewModel.OrderBy;
            ViewData["OrderResultsByAscDesc"] = string.IsNullOrWhiteSpace(searchViewModel.OrderByAscDesc) ? "Asc" : searchViewModel.OrderByAscDesc;

            // Repopulate database-backed dropdown lists for the search form
            var freshLists = new HillSearchViewModel(_repository.GetAllHillClassifications(), _repository.GetAllWalkingAreas());
            searchViewModel.HillClassList = freshLists.HillClassList;
            searchViewModel.HillAreaList = freshLists.HillAreaList;

            int iShowMap = 0;

            List<MapMarker> lstHillMarkers = [];
            foreach (Hill oHill in searchViewModel.HillsFound)
            {
                if (!string.IsNullOrWhiteSpace(oHill.Gridref10))
                {
                    MapMarker oMM = new()
                    {
                        OSMap10 = oHill.Gridref10,
                        popupText = WalkingStick.HillPopup(oHill)
                    };
                    lstHillMarkers.Add(oMM);
                    iShowMap = 1;
                }
                else if (!string.IsNullOrWhiteSpace(oHill.Gridref))
                {
                    MapMarker oMM = new()
                    {
                        OSMap10 = WalkingStick.GridrefToGridRef10(oHill.Gridref),
                        popupText = WalkingStick.HillPopup(oHill)
                    };
                    lstHillMarkers.Add(oMM);
                    iShowMap = 1;
                }
            }

            ViewData["ShowMap"] = iShowMap;
            ViewData["MarkerMarkers"] = lstHillMarkers;

            return View(searchViewModel);
        }

        public ActionResult AscentSearch()
        {
            return this.View();
        }

    }
}
