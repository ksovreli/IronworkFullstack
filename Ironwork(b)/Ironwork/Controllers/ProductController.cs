using AutoMapper;
using Ironwork.Data;
using Ironwork.DTOs;
using Ironwork.Entities.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;

namespace Ironwork.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public ProductController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductReadDto>>> GetProducts()
        {
            var products = await _context.Products.AsNoTracking().ToListAsync();
            return Ok(_mapper.Map<IEnumerable<ProductReadDto>>(products));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductReadDto>> GetProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            return Ok(_mapper.Map<ProductReadDto>(product));
        }

        [Authorize]
        [HttpPost]
        public async Task<ActionResult<ProductReadDto>> CreateProduct([FromForm] ProductCreateDto productCreateDto, IFormFile imageFile)
        {
            if (imageFile == null || imageFile.Length == 0)
                return BadRequest("ფოტოს ატვირთვა აუცილებელია.");

            try
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");
                if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = Guid.NewGuid().ToString() + ".webp";
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var image = await Image.LoadAsync(imageFile.OpenReadStream()))
                {
                    if (image.Width > 1200)
                    {
                        image.Mutate(x => x.Resize(new SixLabors.ImageSharp.Processing.ResizeOptions
                        {
                            Size = new SixLabors.ImageSharp.Size(1200, 0),
                            Mode = SixLabors.ImageSharp.Processing.ResizeMode.Max
                        }));
                    }

                    await image.SaveAsWebpAsync(filePath, new SixLabors.ImageSharp.Formats.Webp.WebpEncoder
                    {
                        Quality = 80
                    });
                }

                var product = _mapper.Map<Product>(productCreateDto);
                product.ImageUrl = "/images/" + uniqueFileName;

                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                var productReadDto = _mapper.Map<ProductReadDto>(product);
                return CreatedAtAction(nameof(GetProduct), new { id = productReadDto.Id }, productReadDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"სერვერის შეცდომა: {ex.Message}");
            }
        }

        [Authorize]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromForm] ProductCreateDto productUpdateDto, IFormFile? imageFile)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            product.Title = productUpdateDto.Title;
            product.Category = productUpdateDto.Category;

            if (imageFile != null && imageFile.Length > 0)
            {
                var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", product.ImageUrl.TrimStart('/'));
                if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);

                var fileName = Guid.NewGuid().ToString() + ".webp";
                var newPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", fileName);

                using (var image = await Image.LoadAsync(imageFile.OpenReadStream()))
                {
                    if (image.Width > 1200) image.Mutate(x => x.Resize(1200, 0));
                    await image.SaveAsWebpAsync(newPath, new SixLabors.ImageSharp.Formats.Webp.WebpEncoder { Quality = 80 });
                }
                product.ImageUrl = "/images/" + fileName;
            }

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", product.ImageUrl.TrimStart('/'));
            if (System.IO.File.Exists(filePath)) System.IO.File.Delete(filePath);

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}