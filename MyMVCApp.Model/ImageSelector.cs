
using System.Collections.Generic;
using System.Linq;
using MyMVCApp.DALEF.Entities;


namespace MyMVCAppCS.Models
{


    public class ImageSelector
    {
        public List<Walk_AssociatedFile> SelectImages(SearchTerm searchTerm, List<Walk_AssociatedFile> sourceImages)
        {
            var selectedImages = new List<Walk_AssociatedFile>();

            switch (searchTerm.SearchType)
            {
                case SearchTermSelection.ImageCaption:
                      selectedImages= sourceImages.FindAll(image => image.WalkAssociatedFileCaption.ToLower().StartsWith(searchTerm.StringVals[0] + " ") ||
                                         image.WalkAssociatedFileCaption.ToLower().EndsWith(" " + searchTerm.StringVals[0]) ||
                                         image.WalkAssociatedFileCaption.ToLower().Contains(" " + searchTerm.StringVals[0] + " ") ||
                                         image.WalkAssociatedFileCaption.ToLower().Equals(searchTerm.StringVals[0]));

                    for (int iSearchWord=1; iSearchWord < searchTerm.StringVals.Length; iSearchWord++ )
                    {
                        List<Walk_AssociatedFile> additionalSearchTermImages =
                            sourceImages.FindAll(
                                image =>
                                image.WalkAssociatedFileCaption.ToLower().StartsWith(
                                    searchTerm.StringVals[iSearchWord] + " ")
                                ||
                                image.WalkAssociatedFileCaption.ToLower().EndsWith(
                                    " " + searchTerm.StringVals[iSearchWord])
                                ||
                                image.WalkAssociatedFileCaption.ToLower().Contains(
                                    " " + searchTerm.StringVals[iSearchWord] + " "));
                        
                        selectedImages = selectedImages.Intersect(additionalSearchTermImages).ToList();
                    }
                    break;
                case SearchTermSelection.ImageName:
                    selectedImages = sourceImages.FindAll(image => image.WalkAssociatedFileName.ToLower().Contains(searchTerm.StringVals[0]));

                    for (int iSearchWord = 1; iSearchWord < searchTerm.StringVals.Length; iSearchWord++)
                    {
                        List<Walk_AssociatedFile> additionalSearchTermImages = sourceImages.FindAll(image => image.WalkAssociatedFileName.ToLower().Contains(searchTerm.StringVals[iSearchWord]));

                        selectedImages = selectedImages.Intersect(additionalSearchTermImages).ToList();
                    }
                    break;           
            }
            return selectedImages;
        }
    }
}