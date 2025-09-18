using CrudApi.ProductDtos;
using CrudApi.Services.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Asn1.Ocsp;

namespace CrudApi.Controllers
{
    [ApiController]
    [Route("api/task")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _service;
        private readonly ResponseDto _response;

        public ProductController(IProductService service)
        {
            _service = service;
            _response = new ResponseDto();
        }

      
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateProductDto dto, CancellationToken cancellationToken)
        {
            try
            {
                var result = await _service.CreateProductAsync(dto, cancellationToken);
                _response.Result = result;
                _response.Message = "Product created successfully";
                return CreatedAtAction(nameof(Get), new { id = result.ProductId }, _response);
            }
            catch (Exception ex)
            {
                _response.IsSuccess = false;
                _response.Message = $"Error: {ex.Message}";
                return BadRequest(_response);
            }
        }

        // ✅ Get Product by Id - Public
        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id, CancellationToken cancellationToken)
        {
            var result = await _service.GetProductAsync(id, cancellationToken);
            if (result == null)
            {
                _response.IsSuccess = false;
                _response.Message = "Product not found";
                return NotFound(_response);
            }

            _response.Result = result;
            return Ok(_response);
        }

        // ✅ Get All Products - Public
        [HttpGet("all")]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var results = await _service.GetAllProductsAsync(cancellationToken);
            _response.Result = results;
            return Ok(_response);
        }


        [HttpPut("update/{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateProductDto dto, CancellationToken cancellationToken)
        {
            var success = await _service.UpdateProductAsync(id, dto, cancellationToken);
            if (!success)
            {
                _response.IsSuccess = false;
                _response.Message = "Product not found or could not be updated";
                return NotFound(_response);
            }

            _response.Message = "Product updated successfully";
            return Ok(_response);
        }

        // ✅ Delete Product - Allowed for Admin only
       
        [HttpDelete("delete/{id:int}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var success = await _service.DeleteProductAsync(id, cancellationToken);
            if (!success)
            {
                _response.IsSuccess = false;
                _response.Message = "Product not found or could not be deleted";
                return NotFound(_response);
            }

            _response.Message = "Product deleted successfully";
            return Ok(_response);
        }
    }
}
