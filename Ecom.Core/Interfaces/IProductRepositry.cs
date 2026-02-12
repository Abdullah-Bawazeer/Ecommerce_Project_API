using Ecom.Core.DTO;
using Ecom.Core.Entites.product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.Core.Interfaces
{
    public interface IProductRepositry :IGenericRepositry<Product>
    {
        // FOR FETUTRE 
        Task<bool> AddAsync(AddProductDTO productDTO);
        Task<bool> UpdateAsync(UpdateProductDTO UpdateproductDTO);
        Task<bool> DeleteAsync(Product product);
    }
}
