using AutoMapper;
using Ecom.Core.DTO;
using Ecom.Core.Entites.product;
using Ecom.Core.Interfaces;
using Ecom.Core.Services;
using Ecom.infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.infrastructure.Repositries
{
    public class ProductRepositry : GenericRepositry<Product>, IProductRepositry
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly IImageMangementService _imageMangementService;
        public ProductRepositry(AppDbContext context, IMapper mapper, IImageMangementService imageMangementService) : base(context)
        {
            this._context = context;
            _mapper = mapper;
            _imageMangementService = imageMangementService;
        }

        public async Task<bool> AddAsync(AddProductDTO productDTO)
        {
            if (productDTO is null)
                return false;
            var produt = _mapper.Map<Product>(productDTO);
            await _context.Products.AddAsync(produt);
            await _context.SaveChangesAsync();
            var imagePath =await _imageMangementService.AddImageAsync(productDTO.Photo, productDTO.Name);
            var photo = imagePath.Select(path => new Photo
            {
                ImageName = path,
                ProductId = produt.Id
            }).ToList();
            await _context.Photos.AddRangeAsync(photo);
            await _context.SaveChangesAsync();
            return true;

        }

      

        public async Task<bool> UpdateAsync(UpdateProductDTO UpdateproductDTO)
        {
            if (UpdateproductDTO is null)
                return false;
            var Findprodut = await _context.Products.Include(x=>x.Category)
                .Include(x=>x.Photos).FirstOrDefaultAsync(p=>p.Id == UpdateproductDTO.Id);
            if(Findprodut is null)
                return false;
            _mapper.Map(UpdateproductDTO, Findprodut);
            var FindPhoto = await  _context.Photos.Where(m=>m.ProductId == UpdateproductDTO.Id).ToListAsync();
            foreach(var item in FindPhoto)
            {
                _imageMangementService.DeleteImageAsync(item.ImageName);
            }
            _context.Photos.RemoveRange(FindPhoto);
            var ImagePath = await _imageMangementService.AddImageAsync(UpdateproductDTO.Photo ,UpdateproductDTO.Name);

            var photo = ImagePath.Select(path => new Photo
            {
                ImageName = path,
                ProductId = UpdateproductDTO.Id,    
            }).ToList();
            await _context.Photos.AddRangeAsync(photo);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(Product product)
        {
            var photo = await _context.Photos.Where(x=>x.ProductId == product.Id).ToListAsync();
            foreach (var item in photo)
            {
                _imageMangementService.DeleteImageAsync(item.ImageName);
            }
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();  
            return true;
        }

    }
}
