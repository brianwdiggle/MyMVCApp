using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace MyMVCApp.DALEF.Entities
{
    public partial class HillAscent
    {
        public int AscentId { get; set; }
        public DateTime AscentDate { get; set; }
        public short Hillnumber { get; set; }
        public int WalkId { get; set; }

        public virtual Hill HillnumberNavigation { get; set; }
        public virtual Walk Walk { get; set; }
    }
}
