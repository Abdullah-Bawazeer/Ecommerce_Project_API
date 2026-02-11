using AutoMapper;
using Ecom.Core.DTO;
using Ecom.Core.Entites.product;

namespace Ecom.API.Mapping
{
    public class CategoryMapping :Profile
    {
        public CategoryMapping()
        {
            CreateMap<CategoryDTO,Category>().ReverseMap();
            CreateMap<Category, CategoryDTO>().ReverseMap();
        }
    }
}
