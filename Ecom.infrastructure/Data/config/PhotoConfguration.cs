using Ecom.Core.Entites.product;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecom.infrastructure.Data.config
{
    public class PhotoConfguration : IEntityTypeConfiguration<Photo>
    {
        public void Configure(EntityTypeBuilder<Photo> builder)
        {
            builder.HasData(
                new Photo {Id=3,ImageName ="HP" ,ProductId =1 },
                new Photo {Id=4,ImageName ="LENOVA" ,ProductId =1 }
                
                );
        }
    }
}
