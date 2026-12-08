using System.Collections.Generic;
using MyMVCApp.DALEF.Entities;


namespace MyMVCAppCS.Models
{
    public class WalkSearchResults
    {
        public List<Walk> WalksFound { get; set; }

        public string SearchSummary { get; set; }
    }
}