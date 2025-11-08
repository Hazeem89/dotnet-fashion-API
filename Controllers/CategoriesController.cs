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
    public class CategoriesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CategoriesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/categories
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryDto>>> GetCategories([FromQuery] string? slug)
        {
            // If slug parameter is provided, filter by slug
            if (!string.IsNullOrWhiteSpace(slug))
            {
                var categoriesBySlug = await _context.Categories
                    .Include(c => c.Products)
                    .Where(c => c.UrlSlug == slug)
                    .Select(c => new CategoryDto
                    {
                        Id = c.Id,
                        Name = c.Name,
                        Image = c.Image,
                        UrlSlug = c.UrlSlug,
                        Products = c.Products.Select(p => new ProductDto
                        {
                            Id = p.Id,
                            Name = p.Name,
                            Description = p.Description,
                            Price = p.Price,
                            Image = p.Image,
                            UrlSlug = p.UrlSlug
                        }).ToList()
                    })
                    .ToListAsync();

                return Ok(categoriesBySlug);
            }

            // Get all categories with their products
            var categories = await _context.Categories
                .Include(c => c.Products)
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Image = c.Image,
                    UrlSlug = c.UrlSlug,
                    Products = c.Products.Select(p => new ProductDto
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Description = p.Description,
                        Price = p.Price,
                        Image = p.Image,
                        UrlSlug = p.UrlSlug
                    }).ToList()
                })
                .ToListAsync();

            return Ok(categories);
        }

        // GET: api/categories/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CategoryDto>> GetCategory(int id)
        {
            var category = await _context.Categories
                .Include(c => c.Products)
                .Where(c => c.Id == id)
                .Select(c => new CategoryDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Image = c.Image,
                    UrlSlug = c.UrlSlug,
                    Products = c.Products.Select(p => new ProductDto
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Description = p.Description,
                        Price = p.Price,
                        Image = p.Image,
                        UrlSlug = p.UrlSlug
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (category == null)
            {
                return NotFound();
            }

            return Ok(category);
        }

        // POST: api/categories
        [HttpPost]
        public async Task<ActionResult<CategoryDto>> CreateCategory(CreateCategoryDto createCategoryDto)
        {
            // Generate URL slug from name
            var urlSlug = SlugHelper.GenerateSlug(createCategoryDto.Name);

            // Check if slug already exists
            var existingCategory = await _context.Categories
                .FirstOrDefaultAsync(c => c.UrlSlug == urlSlug);

            if (existingCategory != null)
            {
                return BadRequest(new { error = "A category with this name already exists." });
            }

            // Create new category
            var category = new Category
            {
                Name = createCategoryDto.Name,
                Image = createCategoryDto.Image,
                UrlSlug = urlSlug
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            // Return the created category as DTO
            var categoryDto = new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Image = category.Image,
                UrlSlug = category.UrlSlug,
                Products = new List<ProductDto>()
            };

            return CreatedAtAction(nameof(GetCategory), new { id = category.Id }, categoryDto);
        }

        // DELETE: api/categories/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
            {
                return NotFound();
            }

            // Check if category has products (due to Restrict delete behavior)
            var hasProducts = await _context.Products.AnyAsync(p => p.CategoryId == id);
            if (hasProducts)
            {
                return BadRequest(new { error = "Cannot delete category that has products associated with it." });
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}