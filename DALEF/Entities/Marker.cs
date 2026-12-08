using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace MyMVCApp.DALEF.Entities
{
    public partial class Marker
    {
        public Marker()
        {
            Marker_Observation = new HashSet<Marker_Observation>();
            Walk_AssociatedFiles = new HashSet<Walk_AssociatedFile>();
        }

        public int MarkerId { get; set; }
        public string MarkerTitle { get; set; }
        public short? Hillnumber { get; set; }
        public string GpsReference { get; set; }
        public string LocationDescription { get; set; }
        public int? WalkId { get; set; }
        public DateTime DateLeft { get; set; }
        public string Status { get; set; }

        public virtual Hill HillnumberNavigation { get; set; }
        public virtual Marker_Status StatusNavigation { get; set; }
        public virtual Walk Walk { get; set; }
        public virtual ICollection<Marker_Observation> Marker_Observation { get; set; }
        public virtual ICollection<Walk_AssociatedFile> Walk_AssociatedFiles { get; set; }
    }
}
