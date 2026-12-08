using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace MyMVCApp.DALEF.Entities
{
    public partial class Marker_Status
    {
        public Marker_Status()
        {
            Marker = new HashSet<Marker>();
        }

        public string MarkerStatus1 { get; set; }

        public virtual ICollection<Marker> Marker { get; set; }
    }
}
