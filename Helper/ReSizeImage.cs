using Localization;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Helper
{
    public class ReSizeImage
    {
        public Image ResizeImage(Image image, int maxWidth, int maxHeight)
        {
            image.Mutate(x => x.Resize(maxWidth, maxHeight));
            return image;
        }

        public string CheckImageSizeExtension(string imagePath,long imageSize)
        {
            if (imageSize <= 5101546)
            {
                if (Path.GetExtension(imagePath).ToLower().Equals(".jpg") ||
                    Path.GetExtension(imagePath).ToLower().Equals(".png") ||
                    Path.GetExtension(imagePath).ToLower().Equals(".jpeg") ||
                    Path.GetExtension(imagePath).ToLower().Equals(".jfif") ||
                    Path.GetExtension(imagePath).ToLower().Equals(".webp"))
                {
                    return null;
                }
                else
                {
                    return ErrorMessage.ImageExtensionError;
                    
                }
            }
            else
            {
                return ErrorMessage.ImageSizeError;
            }
        }

    }
}
