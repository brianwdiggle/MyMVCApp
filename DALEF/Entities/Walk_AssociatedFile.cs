using System;
using System.Collections.Generic;

// Code scaffolded by EF Core assumes nullable reference types (NRTs) are not used or disabled.
// If you have enabled NRTs for your project, then un-comment the following line:
// #nullable disable

namespace MyMVCApp.DALEF.Entities
{
    public partial class Walk_AssociatedFile
    {
        public int WalkAssociatedFileId { get; set; }
        public int WalkId { get; set; }
        public string WalkAssociatedFileName { get; set; }
        public string WalkAssociatedFileType { get; set; }
        public short WalkAssociatedFileSequence { get; set; }
        public string WalkAssociatedFileCaption { get; set; }
        public int? WalkAssociatedFileMarkerId { get; set; }

        public virtual Walk Walk { get; set; }
        public virtual Marker WalkAssociatedFileMarker { get; set; }
        public virtual Walk_AssociatedFile_Type WalkAssociatedFileTypeNavigation { get; set; }
    }
}
