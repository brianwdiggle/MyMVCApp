using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace MyMVCApp.DALEF.Entities
{
    public partial class Class
    {
        public Class()
        {
            Classlink = new HashSet<Classlink>();
        }

        public short SortSeq { get; set; }
        public string Classref { get; set; }
        public string Classname { get; set; }
        public string ClassType { get; set; }

        public virtual ICollection<Classlink> Classlink { get; set; }
    }
}
