using Microsoft.AspNetCore.Mvc.Rendering;
using MyMVCApp.DALEF.Entities;

namespace MyMVCAppCore.ViewModels
{
    public class MarkerSearchViewModel
    {
        private static readonly string[] Months =
        [
            "Jan", "Feb", "Mar", "Apr", "May", "Jun",
            "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"
        ];

        private static readonly string[] AndOrOperators = ["AND", "OR"];

        public MarkerSearchViewModel()
        {
            this.FieldCombinationList = new SelectList(AndOrOperators.Select(x => new { value = x, text = x }), "value", "text", "AND");
            this.DateFromMonthList = new SelectList(Months.Select(x => new { value = x, text = x }), "value", "text", "Jan");
            this.DateToMonthList = new SelectList(Months.Select(x => new { value = x, text = x }), "value", "text", "Jan");
        }

        public string? SearchMarkerTitle { get; set; }

        public string? SearchMarkerDescription { get; set; }

        public string? SearchMarkerHill { get; set; }

        public SelectList? FieldCombinationList { get; set; }
        public string? FieldCombination { get; set; }

        // Length search
        public SelectList? LengthGtLtList { get; set; }
        public string? LengthGtLt { get; set; }
        public string? SearchLength { get; set; }

        // Date search
        public string? DateFromDay { get; set; }
        public SelectList? DateFromMonthList { get; set; }
        public string? DateFromMonth { get; set; }
        public string? DateFromYear { get; set; }

        public string? DateToDay { get; set; }
        public SelectList? DateToMonthList { get; set; }
        public string? DateToMonth { get; set; }
        public string? DateToYear { get; set; }


        // Results below

        public string? SearchSummary { get; set; }

        public bool MarkerResultsAvailable { get; set; }
        public List<Marker>? MarkersFound { get; set; } = [];


    }
}