using AutoMapper;
using Ecom.API.Healper;
using Ecom.Core.DTO;
using Ecom.Core.Entites.product;
using Ecom.Core.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.API.Controllers
{
    public class CategoriesController : BaseController
    {
        public CategoriesController(IUnitOfWork unitOfWork, IMapper mapper) : base(unitOfWork, mapper)
        {
        }

        [HttpGet("get-all")]
        public async Task<IActionResult> get()
        {
            try
            {
                var categories = await _unitOfWork.CategoryRepositry.GetAllAsync();
                if (categories is null)
                    return BadRequest(new ResponseAPI(400));
                return Ok(categories);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);  
            }
        }

        [HttpGet("get-by-id/{Id:int}")]
        public async Task<IActionResult> getbyId(int Id)
        {
            int x = 9;
            try
            {
                var category = await _unitOfWork.CategoryRepositry.GetByIdAsync(Id);
                if(category is null)
                    return BadRequest(new ResponseAPI(400,$"Not found Category Id ={Id}"));
                return Ok(category);
            }
            catch (Exception ex)
            {
                return BadRequest(new ResponseAPI(400));

            }
        }

        [HttpPost("add-category")]
        public async Task<IActionResult> add(CategoryDTO categoryDTO)
        {
            try
            {
                var category = mapper.Map<Category>(categoryDTO);
                await _unitOfWork.CategoryRepositry.AddAsync(category);

                return Ok(new ResponseAPI (200, "Item has been Added"));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("update-category")]
        public async Task<IActionResult> Update(UpdateCategoryDTO categoryDTO)
        {
            try
            {
                var category = mapper.Map<Category>(categoryDTO);
                
                await _unitOfWork.CategoryRepositry.UpdateAsync(category);
                return Ok(new ResponseAPI(200, "Item has been updated"));
            }
            catch (Exception ex)  
            { 
                return BadRequest(ex.Message);  
            }
        }

        [HttpDelete("delete-category/{id}")]
        public async Task<IActionResult> delete(int id )
        {
            try
            {
                await _unitOfWork.CategoryRepositry.DeleteAsync(id);
                return Ok(new ResponseAPI(200, "Item has been deleted"));
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }



    }
}
