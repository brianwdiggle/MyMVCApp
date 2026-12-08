
using System.Collections.Generic;

namespace MyMVCAppCS.Models
{
   using MyMVCApp.DALEF.Entities;

    public class ImageSearchResults
    {
        public List<Walk_AssociatedFile> ImagesFound { get; set; }

        public string SearchSummary { get; set; }
    }
}