using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using MyMVCApp.DALEF.Entities;
using MyMVCApp.DALEF.Interfaces;

namespace MVCAppCore.Controllers
{
    public class ProgressController : Controller
    {
        private readonly IWalkingRepository _repository;

        public ProgressController(IWalkingRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        /// <summary>
        /// Get progress by class type.
        /// Class type of "F" (or "f") is a special class type "favourite" which enables a set of favourite class types.
        /// Note - if adding new classes to the "F" type, make sure that SortSeq is not a duplicate.
        /// </summary>
        public IActionResult Index(string classType = "f")
        {
            char classTypeChar = string.IsNullOrWhiteSpace(classType) ? 'f' : classType.Trim().First();

            List<MyProgress> oProgress = _repository.GetMyProgressByClassType(classTypeChar);
            ViewData["oProgress"] = oProgress;

            return View();
        }
    }
}

