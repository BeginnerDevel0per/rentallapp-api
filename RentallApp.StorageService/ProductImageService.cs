using Microsoft.AspNetCore.Http;
using RentallApp.Core.StorageService;
using RentallApp.Service.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.StorageService
{
    public class ProductImageService : IProductImageService
    {

        public Stream? GetImage(string PathName, string FolderPath)
        {
            var imagePath = Path.Combine(FolderPath, PathName);

            if (System.IO.File.Exists(imagePath))
                return System.IO.File.OpenRead(imagePath);

            else
                return null;
        }

        public async Task<string> UpdateImageAsync(IFormFile NewImage, string ImagePathName, string FolderPath)
        {

            return await SaveImageAsync(NewImage, FolderPath);
        }

        public async Task<string> UploadImageAsync(IFormFile Image, string FolderPath)
        {
            return await SaveImageAsync(Image, FolderPath);
        }
        private async Task<string> SaveImageAsync(IFormFile Image, string FolderPath)
        {
            if (!Image.ContentType.StartsWith("image/"))
            { throw new ClientSideException("Sadece resim dosyası gönderilebilir."); }

            if (!(Image.Length > 0 && Image.Length <= 5242880))
            { throw new ClientSideException("Resim boyutu maksimum 5mb olabilir."); }


            //dosya uzantısı çekiyoruz
            var extent = Path.GetExtension(Image.FileName);
            //yeni dosya adını uzantısıyla birlikte veriyoruz.
            var randomName = $"{Guid.NewGuid()}{extent}";

            var path = Path.Combine(FolderPath, randomName);
            using (var stream = new FileStream(path, FileMode.Create))
            {
                await Image.CopyToAsync(stream);
            }
            return randomName;
        }
    }
}
