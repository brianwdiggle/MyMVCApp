using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace MyMVCApp.DALEF.Entities
{
    public partial class Arealink
    {
        public short Hillnumber { get; set; }
        public string Arearef { get; set; }
        public bool AltArea { get; set; }
        public int AreaLinkId { get; set; }

        public virtual Hill HillnumberNavigation { get; set; }
    }
}
