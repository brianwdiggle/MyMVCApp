using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace MyMVCApp.DALEF.Entities
{
    public partial class Walk_AssociatedFile_Type
    {
        public Walk_AssociatedFile_Type()
        {
            WalkAssociatedFiles = new HashSet<Walk_AssociatedFile>();
        }

        public string WalkAssociatedFileType { get; set; }

        public virtual ICollection<Walk_AssociatedFile> WalkAssociatedFiles { get; set; }
    }
}
