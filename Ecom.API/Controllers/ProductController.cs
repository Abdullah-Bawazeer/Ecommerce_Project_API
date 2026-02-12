using AutoMapper;
using Ecom.API.Healper;
using Ecom.Core.DTO;
using Ecom.Core.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecom.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : BaseController
    {
        public ProductController(IUnitOfWork unitOfWork, IMapper mapper) : base(unitOfWork, mapper)
        {
        }

        [HttpGet("get-all")]
        public async Task<IActionResult> get()
        {
            try
            {
                var products = await _unitOfWork.ProductRepositry
                    .GetAllAsync(x=>x.Category ,x=>x.Photos);
                var result = mapper.Map<List<ProductDTO>>(products);
                if (products is null)
                    return BadRequest(new ResponseAPI(400));
                return Ok(result);
            }
            catch (Exception ex)
            {

                return BadRequest(ex.Message);
            }
        }

        [HttpGet("get-by-id/{id}")]
        public async Task<IActionResult> getById(int id)
        {
            try
            {
                var product = await _unitOfWork.ProductRepositry.GetByIdAsync(id, x => x.Photos);
                var result = mapper.Map<ProductDTO>(product);
                if (result is null)
                    return BadRequest(new ResponseAPI(400));
                return Ok(result);
            }
            catch (Exception ex)
            {

                return BadRequest(new ResponseAPI(400));
            }
        }

        [HttpPost("add-product")]
        public async Task<IActionResult> add(AddProductDTO productDTO)
        {
            try
            {
                await _unitOfWork.ProductRepositry.AddAsync(productDTO);
                return Ok(new ResponseAPI(200));
            }
            catch (Exception ex)
            {

                return BadRequest(new ResponseAPI(400 ,ex.Message));
            }
        }



        [HttpPut("update-product")]
        public async Task<IActionResult> update(UpdateProductDTO productDTO)
        {
            try
            {
                await _unitOfWork.ProductRepositry.UpdateAsync(productDTO);
                return Ok(new ResponseAPI(200));
            }
            catch (Exception ex)
            {

                return BadRequest(error: new ResponseAPI(400, ex.Message));
            }
        }

        [HttpDelete("delete-produt/{id}")]
        public async Task<IActionResult> delete(int id)
        {
            try
            {
                var produt = await _unitOfWork.ProductRepositry.GetByIdAsync(id, x => x.Photos, x => x.Category);
                await _unitOfWork.ProductRepositry.DeleteAsync(produt);
                return Ok(new ResponseAPI(200));
            }
            catch (Exception ex)
            {

                return BadRequest(error: new ResponseAPI(400, ex.Message));
            }
        }
    }
}
