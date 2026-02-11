using Ecom.Core.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.FileProviders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.infrastructure.Repositries.Service
{
    public class ImageMangementService : IImageMangementService
    {
        private readonly IFileProvider _fileProvider;

        public ImageMangementService(IFileProvider fileProvider)
        {
            this._fileProvider = fileProvider;
        }

       
        public async Task<List<string>> AddImageAsync(IFormFileCollection files, string src)
        {
            var SaveImageSrc = new List<string>();  
            var ImageDiractory = Path.Combine("wwwroot","Images",src);
            if(Directory.Exists(ImageDiractory) is not true)
            {
                Directory.CreateDirectory(ImageDiractory);
            }
            foreach(var item in files)
            {
                if(item.Length > 0)
                {
                    // get image name
                    var ImageName = item.FileName;
                    var ImageSrc = $"/Images/{src}/{ImageName}";
                    var root = Path.Combine(ImageDiractory,ImageName);
                    using (FileStream stream = new FileStream(root, FileMode.Create))
                    {
                        await item.CopyToAsync(stream);
                    }
                    SaveImageSrc.Add(ImageName);
                }
            }
            return SaveImageSrc;
        }

        public void DeleteImageAsync( string scr)
        {
            var info = _fileProvider.GetFileInfo(scr);
            var root = info.PhysicalPath;
            File.Delete(root);
        }
    }
}
