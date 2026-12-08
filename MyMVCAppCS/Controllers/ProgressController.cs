using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

using MyMVCApp.DALEF.Interfaces;
using MyMVCApp.DALEF.Repositories;
using MyMVCApp.DALEF.Entities;

namespace MyMVCAppCS.Controllers
{
    public class ProgressController : Controller
    {
        private IWalkingRepository repository;

        public ProgressController()
        {
            this.repository = new EfWalkingRepository(SessionSingleton.Current.ConnectionString);
        }

        /// <summary>
        /// Get progress by class type
        /// Class type of "F" (or "f") is a special class type "favourite" which enables me to define a set of favourite class types.
        /// Note - if adding new classes to the "F" type, make sure that SortSeq is not a duplicate
        /// </summary>
        /// <param name="classType"></param>
        /// <returns></returns>

        public ActionResult Index(string classType = "f")
        {
            char classTypeChar = classType.First();

            
            List<MyProgress> oProgress = this.repository.GetMyProgressByClassType(classTypeChar);
            ViewData["oProgress"] = oProgress;
            return View();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && this.repository is IDisposable disposableRepo)
            {
                disposableRepo.Dispose();
            }
            base.Dispose(disposing);
        }

    }
}
