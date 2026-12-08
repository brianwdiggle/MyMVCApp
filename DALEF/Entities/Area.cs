using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace MyMVCApp.DALEF.Entities
{
    public partial class Area
    {
        public Area()
        {
            Walks = new HashSet<Walk>();
        }

        public string Country { get; set; }
        public string Arearef { get; set; }
        public string Shortname { get; set; }
        public string Areaname { get; set; }
        public string AreaType { get; set; }

        public virtual AreaType AreaTypeNavigation { get; set; }
        public virtual ICollection<Walk> Walks { get; set; }
    }
}
