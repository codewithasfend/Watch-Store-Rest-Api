using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WatchStoreApi.Data;
using WatchStoreApi.Models;

namespace WatchStoreApi.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    [ApiController]
    public class ShoppingCartItemsController : ControllerBase
    {
        private ApiDbContext dbContext;
        public ShoppingCartItemsController(ApiDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {

            var userEmail = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
            var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
            if (user == null)
            {
                return Unauthorized();
            }

            var cartItems = await dbContext.ShoppingCartItems
                  .Where(s => s.UserId == user.Id)
                  .Include(s => s.Product)
                  .Select(s => new
                  {
                      Id = s.Id,
                      Qty = s.Qty,
                      UnitPrice = s.UnitPrice,
                      TotalAmount = s.TotalAmount,
                      ProductId = s.ProductId,
                      ProductName = s.Product.Name,
                      ImageUrl = s.Product.ImageUrl
                  }).ToListAsync();

            return Ok(cartItems);
        }




        // api/shoppingcartitems/add
        [HttpPost("add")]
        public async Task<IActionResult> Post([FromBody] ShoppingCartItem shoppingCartItem)
        {
            var existingCartItem = await dbContext.ShoppingCartItems.FirstOrDefaultAsync(s => s.ProductId == shoppingCartItem.ProductId && s.UserId == shoppingCartItem.UserId);
            if (existingCartItem != null)
            {
                existingCartItem.Qty += shoppingCartItem.Qty;
                existingCartItem.TotalAmount = existingCartItem.UnitPrice * existingCartItem.Qty;
            }
            else
            {
                var productRecord = await dbContext.Products.FindAsync(shoppingCartItem.ProductId);


                var newCartItem = new ShoppingCartItem
                {
                    UserId = shoppingCartItem.UserId,
                    ProductId = shoppingCartItem.ProductId,
                    Qty = shoppingCartItem.Qty,
                    UnitPrice = productRecord.Price,
                    TotalAmount = productRecord.Price * shoppingCartItem.Qty
                };
                await dbContext.ShoppingCartItems.AddAsync(newCartItem);
            }
            await dbContext.SaveChangesAsync();
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut]
        public async Task<IActionResult> Put([FromQuery] int productId, [FromQuery] string action)
        {
            var userEmail = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
            var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
            if (user == null)
            {
                return Unauthorized();
            }
            var cartItem = await dbContext.ShoppingCartItems.FirstOrDefaultAsync(s => s.ProductId == productId && s.UserId == user.Id);

            if (cartItem == null)
            {
                return NotFound("Product not found in the cart.");
            }
            switch (action.ToLower())
            {
                case "increase":
                    cartItem.Qty += 1;
                    break;

                case "decrease":
                    if (cartItem.Qty > 1)
                        cartItem.Qty -= 1;
                    else
                        dbContext.ShoppingCartItems.Remove(cartItem);
                    break;

                default:
                    return BadRequest("Invalid action.Use increase or decrease");

            }

            cartItem.TotalAmount = cartItem.UnitPrice * cartItem.Qty;
            await dbContext.SaveChangesAsync();
            return Ok("Shopping cart updated.");

        }

        // api/shoppingcartitems/remove/1
        [HttpDelete("remove/{productId}")]
        public async Task<IActionResult> Delete(int productId)
        {
            var userEmail = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
            var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
            if (user == null)
            {
                return Unauthorized();
            }
            var cartItem = await dbContext.ShoppingCartItems.FirstOrDefaultAsync(s => s.ProductId == productId && s.UserId == user.Id);

            if (cartItem == null)
            {
                return NotFound("Product not found in the cart.");
            }
            dbContext.ShoppingCartItems.Remove(cartItem);
            await dbContext.SaveChangesAsync();
            return Ok("record deleted...");
        }

    }
}
