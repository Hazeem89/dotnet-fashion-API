using FreakyFashion.Data;
using FreakyFashion.Helpers;
using FreakyFashion.Models.DTOs;
using FreakyFashion.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FreakyFashion.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductDto>>> GetProducts([FromQuery] string? slug)
        {
            // If slug parameter is provided, filter by slug
            if (!string.IsNullOrWhiteSpace(slug))
            {
                var productsBySlug = await _context.Products
                    .Where(p => p.UrlSlug == slug)
                    .Select(p => new ProductDto
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Description = p.Description,
                        Price = p.Price,
                        Image = p.Image,
                        UrlSlug = p.UrlSlug
                    })
                    .ToListAsync();

                return Ok(productsBySlug);
            }

            // Get all products
            var products = await _context.Products
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    Image = p.Image,
                    UrlSlug = p.UrlSlug
                })
                .ToListAsync();

            return Ok(products);
        }

        // GET: api/products/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ProductDto>> GetProduct(int id)
        {
            var product = await _context.Products
                .Where(p => p.Id == id)
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    Image = p.Image,
                    UrlSlug = p.UrlSlug
                })
                .FirstOrDefaultAsync();

            if (product == null)
            {
                return NotFound();
            }

            return Ok(product);
        }

        // POST: api/products
        [HttpPost]
        public async Task<ActionResult<ProductDto>> CreateProduct(CreateProductDto createProductDto)
        {
            // Validate that at least one category is provided
            if (createProductDto.Categories == null || !createProductDto.Categories.Any())
            {
                return BadRequest(new { error = "At least one category is required." });
            }

            // Get the first category ID (as per specification)
            var categoryId = createProductDto.Categories[0];

            // Check if category exists
            var categoryExists = await _context.Categories.AnyAsync(c => c.Id == categoryId);
            if (!categoryExists)
            {
                return BadRequest(new { error = $"Category with ID {categoryId} does not exist." });
            }

            // Generate URL slug from name
            var urlSlug = SlugHelper.GenerateSlug(createProductDto.Name);

            // Check if slug already exists
            var existingProduct = await _context.Products
                .FirstOrDefaultAsync(p => p.UrlSlug == urlSlug);

            if (existingProduct != null)
            {
                // Make slug unique by appending a number
                var count = await _context.Products
                    .Where(p => p.UrlSlug.StartsWith(urlSlug))
                    .CountAsync();
                urlSlug = $"{urlSlug}-{count + 1}";
            }

            // Create new product
            var product = new Product
            {
                Name = createProductDto.Name,
                Description = createProductDto.Description,
                Price = createProductDto.Price,
                Image = createProductDto.Image,
                UrlSlug = urlSlug,
                CategoryId = categoryId
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            // Return the created product as DTO
            var productDto = new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price,
                Image = product.Image,
                UrlSlug = product.UrlSlug
            };

            return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, productDto);
        }

        // DELETE: api/products/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}