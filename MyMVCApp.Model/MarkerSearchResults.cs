using System.Collections.Generic;
using MyMVCApp.DALEF.Entities;

namespace MyMVCAppCS.Models
{


    public class MarkerSearchResults
    {
        public List<Marker> MarkersFound { get; set; }

        public string SearchSummary { get; set; }
    }
}