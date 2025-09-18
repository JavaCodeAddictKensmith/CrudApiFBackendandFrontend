using CrudApi.Data;
using CrudApi.Entity;
using CrudApi.ProductDtos;
using CrudApi.Services.IServices;
using Microsoft.EntityFrameworkCore;

namespace CrudApi.Services
{

    public class ProductService : IProductService
    {
        private readonly AppDbContext _context;

        public ProductService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ProductResponseDto> CreateProductAsync(CreateProductDto dto, CancellationToken cancellationToken = default)
        {
            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Status= dto.Status,
                
            };

            await _context.Products.AddAsync(product, cancellationToken);

            try
            {
                await _context.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateConcurrencyException ex)
            {
                throw new InvalidOperationException("Concurrency conflict while creating product", ex);
            }

            return MapToResponseDto(product);
        }

        public async Task<ProductResponseDto?> GetProductAsync(int id, CancellationToken cancellationToken = default)
        {
            var product = await _context.Products
                .AsNoTracking() // no tracking for read
                .FirstOrDefaultAsync(p => p.ProductId == id, cancellationToken);

            return product == null ? null : MapToResponseDto(product);
        }

        public async Task<List<ProductResponseDto>> GetAllProductsAsync(CancellationToken cancellationToken = default)
        {
            var products = await _context.Products
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            return products.Select(MapToResponseDto).ToList();
        }

        public async Task<bool> UpdateProductAsync(int id, UpdateProductDto dto, CancellationToken cancellationToken = default)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.ProductId == id, cancellationToken);

            if (product == null)
                return false;

            product.Name = dto.Name;
           
            product.Description = dto.Description;
            product.Status = dto.Status;
           
            

            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<bool> DeleteProductAsync(int id, CancellationToken cancellationToken = default)
        {
            var product = await _context.Products
                .FirstOrDefaultAsync(p => p.ProductId == id, cancellationToken);

            if (product == null)
                return false;

            _context.Products.Remove(product);
            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }

        private ProductResponseDto MapToResponseDto(Product product) =>
            new ProductResponseDto
            {
                ProductId = product.ProductId,
                Name = product.Name,
                Description = product.Description,
                Status= product.Status
                
            };
    }


    // public class ProductService : IProductService
    // {
    //     private readonly IUnitOfWork _unitOfWork;
    //     //private readonly ApplicationDbContext _context;

    //     public ProductService(IUnitOfWork unitOfWork
    //         //ApplicationDbContext context
    //         )
    //     {
    //         _unitOfWork = unitOfWork;
    //         //_context = context;
    //     }

    //     public async Task<ProductResponseDto> CreateProductAsync(CreateProductDto dto, CancellationToken cancellationToken = default)
    //     {
    //         var product = new Product { Name = dto.Name, Description = dto.Description, Price = dto.Price};

    //         await _unitOfWork.Product.AddAsync(product, cancellationToken);

    //         try
    //         {
    //             await _unitOfWork.SaveAsync(cancellationToken);
    //         }
    //         catch (DbUpdateConcurrencyException ex)
    //         {
    //             throw new InvalidOperationException("Concurrency conflict while creating product", ex);
    //         }

    //         return MapToResponseDto(product);
    //     }

    //     public async Task<ProductResponseDto?> GetProductAsync(int id, CancellationToken cancellationToken = default)
    //     {
    //         var product = await _unitOfWork.Product.GetAsync(
    //    p => p.ProductId == id,
    //    includeProperties: null, // optional if you want related data
    //    tracked: false,
    //    cancellationToken: cancellationToken
    //);

    //         return product == null ? null : MapToResponseDto(product);
    //     }

    //     public async Task<List<ProductResponseDto>> GetAllProductsAsync(CancellationToken cancellationToken = default)
    //     {

    //         var products = await _unitOfWork.Product.GetAllAsync(
    //             includeProperties: null,
    //             cancellationToken: cancellationToken
    //         );

    //         return products.Select(MapToResponseDto).ToList();
    //     }



    //     public async Task<bool> UpdateProductAsync(int id, UpdateProductDto dto, CancellationToken cancellationToken = default)
    //     {
    //         // Get product without tracking first
    //         var product = await _unitOfWork.Product.GetAsync(
    //             p => p.ProductId == id,
    //             includeProperties: null,
    //             tracked: true, // we want EF tracking here since we’ll modify the entity
    //             cancellationToken: cancellationToken
    //         );

    //         if (product == null)
    //             return false;

    //         // Update fields
    //         product.Name = dto.Name;
    //         product.Price = dto.Price;
    //         product.Description = dto.Description;
    //         product.StockQuantity = dto.StockQuantity;

    //         // Save changes
    //         await _unitOfWork.SaveAsync(cancellationToken);
    //         return true;
    //     }

    //     public async Task<bool> DeleteProductAsync(int id, CancellationToken cancellationToken = default)
    //     {
    //         var product = await _unitOfWork.Product.GetAsync(
    //             p => p.ProductId == id,
    //             includeProperties: null,
    //             tracked: true, // must be tracked for removal
    //             cancellationToken: cancellationToken
    //         );

    //         if (product == null)
    //             return false;

    //         _unitOfWork.Product.Remove(product);
    //         await _unitOfWork.SaveAsync(cancellationToken);

    //         return true;
    //     }



    //     private ProductResponseDto MapToResponseDto(Product product) =>
    //         new ProductResponseDto { ProductId = product.ProductId, Description = product.Description, Name = product.Name, Price = product.Price, StockQuantity = product.StockQuantity };
    // }

}
