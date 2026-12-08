using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace MyMVCApp.DALEF.Entities
{
    public partial class AreaType
    {
        public AreaType()
        {
            Areas = new HashSet<Area>();
        }

        public string AreaTypeCode { get; set; }
        public string AreaTypeName { get; set; }

        public virtual ICollection<Area> Areas { get; set; }
    }
}
