using E_Commerce.Abstractions.Consts;
using E_Commerce.Authentication.Filters;
using E_Commerce.Contracts.CartItems;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;


namespace E_Commerce.Controllers
{
    [Route("[controller]")]
    [ApiController]
    
    public class CartItemController(ICartItemsService cartItemsService) : ControllerBase
    {
        private readonly ICartItemsService _cartItemsService = cartItemsService;

        [HttpGet("")]
        
        [Authorize(Roles = DefaultRoles.Admin)]
        public async Task<IActionResult> GetAllAsync(CancellationToken cancellationToken)
        {
            var result= await _cartItemsService.GetAllAsync(cancellationToken);
            return Ok(result);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = DefaultRoles.Admin)]
        public async Task<IActionResult> GetAsync([FromRoute] int id ,CancellationToken cancellationToken)
        {
            var result = await _cartItemsService.GetAsync(id,cancellationToken);

            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPost("")]
        [Authorize(Roles = DefaultRoles.Member)]
        public async Task<IActionResult> AddAsync([FromBody]CartItemsRequest request , CancellationToken cancellationToken)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId is null)
                return Unauthorized();
            var result = await _cartItemsService.AddAsync(request, userId, cancellationToken);

            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPut("{id}")]
        [Authorize(Roles = DefaultRoles.Member)]
        public async Task<IActionResult> UpdateAsync([FromRoute] int id , [FromBody] CartItemsRequest request , CancellationToken cancellationToken)
        {
            var result = await _cartItemsService.UpdateAsync(id,request,cancellationToken);

            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }
    }
}
