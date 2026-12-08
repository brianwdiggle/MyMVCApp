using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace MyMVCApp.DALEF.Entities
{
    public partial class Hill
    {
        public Hill()
        {
            Arealink = new HashSet<Arealink>();
            Classlink = new HashSet<Classlink>();
            HillAscent = new HashSet<HillAscent>();
            Marker = new HashSet<Marker>();
        }

        public short Hillnumber { get; set; }
        public string Hillname { get; set; }
        public double? Section { get; set; }
        public string Classification { get; set; }
        public double Metres { get; set; }
        public double? Feet { get; set; }
        public string Gridref { get; set; }
        public string Gridref10 { get; set; }
        public string Colgridref { get; set; }
        public double? Colheight { get; set; }
        public double? Drop { get; set; }
        public string Feature { get; set; }
        public string Observations { get; set; }
        public string Survey { get; set; }
        public DateTime? Revision { get; set; }
        public string Comments { get; set; }
        public string Map { get; set; }
        public string Map25 { get; set; }
        public int? Xcoord { get; set; }
        public int? Ycoord { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public short NumberOfAscents { get; set; }
        public DateTime? FirstClimbedDate { get; set; }

        public virtual ICollection<Arealink> Arealink { get; set; }
        public virtual ICollection<Classlink> Classlink { get; set; }
        public virtual ICollection<HillAscent> HillAscent { get; set; }
        public virtual ICollection<Marker> Marker { get; set; }
    }
}
