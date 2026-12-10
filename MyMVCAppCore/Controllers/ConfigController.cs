using System;
using Microsoft.AspNetCore.Mvc;
using MVCAppCore.Services;
using MyMVCApp.Model;

namespace MVCAppCore.Controllers
{
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
    public class ConfigController : Controller
    {
        private readonly IAppStateService _appState;

        public ConfigController(IAppStateService appState)
        {
            _appState = appState ?? throw new ArgumentNullException(nameof(appState));
        }

        public IActionResult Index()
        {
            if (_appState.DataTierTarget.Equals(WalkingConstants.LIVE_DB_TIER))
            {
                _appState.DataTierTarget = WalkingConstants.TEST_DB_TIER;
            }
            else
            {
                _appState.DataTierTarget = WalkingConstants.LIVE_DB_TIER;
            }

            string referer = Request.Headers["Referer"].ToString();
            if (!string.IsNullOrEmpty(referer))
            {
                return Redirect(referer);
            }

            return RedirectToAction("Index", "HillAscent", new { OrderBy = "DateDesc" });
        }
    }
}

