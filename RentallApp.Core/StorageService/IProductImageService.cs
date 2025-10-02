using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RentallApp.Core.StorageService
{
    public interface IProductImageService
    {
        Stream? GetImage(string PathName, string FolderPath);

        Task<string> UploadImageAsync(IFormFile Image, string FolderPath);

        Task<string> UpdateImageAsync(IFormFile NewImage, string ImagePathName, string FolderPath);

     
    }
}
