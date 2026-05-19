namespace ECommerceManagement.Helper
{
    public class ImageHelper
    {

        private static string ImageRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");


        public static (string path, string msg) SaveImages(IFormFile imageFile)
        {

            if (imageFile == null || imageFile.Length <= 0)
            {
                return ("", "Image is Required");
            }

            if (!Directory.Exists(ImageRootPath))
            {
                Directory.CreateDirectory(ImageRootPath);
            }

            var imagePath = Path.Combine(ImageRootPath, imageFile.FileName);

            if (File.Exists(imagePath))
            {
                using var fs = new FileStream(imagePath, FileMode.Create);
                imageFile.CopyTo(fs);
            }
            return (imageFile.FileName, "Image Uploaded Successfully");
        }
        public static bool DeleteImage(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                return false;
            }
            var name = Path.Combine(ImageRootPath, fileName);
            if (File.Exists(name)) 
                File.Delete(name);

             return true;

        }
    }
}