using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace MyMVCApp.DALEF.Entities
{
    public partial class MarylynParentChild
    {
        public int MarlylnParentChildId { get; set; }
        public string ParentRegionAreaRef { get; set; }
        public string ChildRegionAreaRef { get; set; }
    }
}
