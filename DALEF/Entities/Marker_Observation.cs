using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace MyMVCApp.DALEF.Entities
{
    public partial class Marker_Observation
    {
        public int MarkerObservationId { get; set; }
        public int MarkerId { get; set; }
        public bool FoundFlag { get; set; }
        public int WalkId { get; set; }
        public string ObservationText { get; set; }
        public DateTime DateOfObservation { get; set; }

        public virtual Marker Marker { get; set; }
        public virtual Walk Walk { get; set; }
    }
}
