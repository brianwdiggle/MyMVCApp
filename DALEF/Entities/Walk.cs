using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace MyMVCApp.DALEF.Entities
{
    public partial class Walk
    {
        public Walk()
        {
            HillAscent = new HashSet<HillAscent>();
            Marker = new HashSet<Marker>();
            Marker_Observation = new HashSet<Marker_Observation>();
            Walk_AssociatedFiles = new HashSet<Walk_AssociatedFile>();
        }

        public int WalkId { get; set; }
        [Display(Name = "Walk Date")]
        public DateTime WalkDate { get; set; }

        public string WalkDescription { get; set; }
        public string WalkTitle { get; set; }
        public string WalkSummary { get; set; }
        public string WalkStartPoint { get; set; }
        public string WalkEndPoint { get; set; }
        public string WalkType { get; set; }
        public string WalkAreaName { get; set; }
        public double? CartographicLength { get; set; }
        public short? MetresOfAscent { get; set; }
        public string WalkCompanions { get; set; }
        public int? WalkTotalTime { get; set; }
        public double? WalkAverageSpeedKmh { get; set; }
        public double? MovingAverageKmh { get; set; }
        public string WalkConditions { get; set; }

        public virtual Area WalkAreaNameNavigation { get; set; }
        public virtual WalkType WalkTypeNavigation { get; set; }
        public virtual ICollection<HillAscent> HillAscent { get; set; }
        public virtual ICollection<Marker> Marker { get; set; }
        public virtual ICollection<Marker_Observation> Marker_Observation { get; set; }
        public virtual ICollection<Walk_AssociatedFile> Walk_AssociatedFiles { get; set; }
    }
}
