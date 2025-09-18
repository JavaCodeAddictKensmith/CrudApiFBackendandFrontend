using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrudApi.ProductDtos
{
    public class ProductResponseDto
    {
        public int ProductId { get; set; }
        public string Description { get; set; }
        public string Name { get; set; }
        public string Status { get; set; }

    }
}
