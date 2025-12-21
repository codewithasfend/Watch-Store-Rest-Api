using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using WatchStoreApi.Data;
using WatchStoreApi.Models;

namespace WatchStoreApi.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private ApiDbContext dbContext;
        public ProductsController(ApiDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        // api/products?categoryId=1&material=Steel&gender=male&minPrice=200&maxPrice=2000&pageNumber=1&pageSize=10

        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] string search, [FromQuery] int? categoryId, [FromQuery] string material, [FromQuery] string gender, [FromQuery] decimal? minPrice, [FromQuery] decimal? maxPrice, [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 5)
        {
            var query = dbContext.Products.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(p => p.Name.ToLower().Contains(search.ToLower()) || p.Description.ToLower().Contains(search.ToLower()));
            }


            if (!string.IsNullOrEmpty(material))
            {
                query = query.Where(p => p.Material.ToLower() == material.ToLower());
            }
            if (!string.IsNullOrEmpty(gender))
            {
                query = query.Where(p => p.Gender.ToLower() == gender.ToLower());
            }
            if (minPrice.HasValue)
            {
                query = query.Where(p => p.Price >= minPrice.Value);
            }
            if (maxPrice.HasValue)
            {
                query = query.Where(p => p.Price <= maxPrice.Value);
            }
            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            var products = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();


            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var product = await dbContext.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);

        }


        [Authorize(Roles = "Admin")]

        [HttpPost]
        public async Task<IActionResult> Post([FromForm] Product product)
        {

            var guid = Guid.NewGuid();
            var filePath = Path.Combine("wwwroot", guid + ".jpg");
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await product.Image.CopyToAsync(fileStream);
            }
            product.ImageUrl = filePath.Substring(8);

            if (product == null)
            {
                return BadRequest("Product is null");
            }
            await dbContext.Products.AddAsync(product);
            await dbContext.SaveChangesAsync();
            return StatusCode(StatusCodes.Status201Created);
        }

        // api/products/id
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromForm] Product product)
        {
            var existingProduct = await dbContext.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (existingProduct != null)
            {
                existingProduct.Name = product.Name;
                existingProduct.Description = product.Description;
                existingProduct.Price = product.Price;
                existingProduct.CategoryId = product.CategoryId;
                if (product.Image != null)
                {
                    if (!string.IsNullOrEmpty(existingProduct.ImageUrl))
                    {
                        var oldImagePath = Path.Combine("wwwroot", existingProduct.ImageUrl);
                        if (System.IO.File.Exists(oldImagePath))
                            System.IO.File.Delete(oldImagePath);
                    }

                    var guid = Guid.NewGuid();
                    var filePath = Path.Combine("wwwroot", guid + ".jpg");
                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await product.Image.CopyToAsync(fileStream);
                    }
                    existingProduct.ImageUrl = filePath.Substring(8);


                }
                await dbContext.SaveChangesAsync();
                return Ok("Record updated....");
            }
            return NotFound();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existingProduct = await dbContext.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (existingProduct != null)
            {
                if (!string.IsNullOrEmpty(existingProduct.ImageUrl))
                {
                    var oldImagePath = Path.Combine("wwwroot", existingProduct.ImageUrl);
                    if (System.IO.File.Exists(oldImagePath))
                        System.IO.File.Delete(oldImagePath);
                }

                dbContext.Products.Remove(existingProduct);
                await dbContext.SaveChangesAsync();
                return Ok("Record has been deleted...");
            }
            return NotFound();
        }
    }
}
