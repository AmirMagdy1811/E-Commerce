using E_Commerce.Abstractions.Consts;
using E_Commerce.Contracts.Orders;
using E_Commerce.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace E_Commerce.Controllers
{
    [Route("[controller]")]
    [ApiController]
   
    public class OrderController(IOrdersService ordersService ) : ControllerBase
    {
        private readonly IOrdersService _ordersService = ordersService;
        

        [HttpGet("")]

        [Authorize(Roles = DefaultRoles.Admin)]
        public async Task<IActionResult> GetAllAsync(CancellationToken cancellationToken)
        {
            var orders = await _ordersService.GetAllAsync(cancellationToken);
            return Ok(orders);
        }

        [HttpGet("{id}")]
        [Authorize(Roles = DefaultRoles.Admin)]
        public async Task<IActionResult> GetAsync([FromRoute] int id , CancellationToken cancellationToken)
        {
            var order = await _ordersService.GetAsync(id, cancellationToken);
            return order.IsSuccess ? Ok(order.Value) : order.ToProblem();
        }
        [HttpGet("UserId")]
        [Authorize]
        public async Task<IActionResult> GetByUserIdAsync( CancellationToken cancellationToken)
        {
            var UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (UserId is null)
                return Unauthorized(); 

            var order = await _ordersService.GetByUserIdAsync(UserId, cancellationToken);
            return order.IsSuccess ? Ok(order.Value) : order.ToProblem();
        }

        [HttpPost("")]
        [Authorize(Roles = DefaultRoles.Member)]
        public async Task<IActionResult> AddAsync ( CancellationToken cancellation=default)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (userId is null)
                return Unauthorized();

            var result = await _ordersService.AddAsync(userId, cancellation);

            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }


    

        [HttpPut("{id}")]
        [Authorize(Roles = DefaultRoles.Admin)]
        public async Task<IActionResult> UpdateAsync([FromRoute] int id, [FromBody] OrderRequest request, CancellationToken cancellationToken)
        {
            var result = await _ordersService.UpdateAsync(id, request, cancellationToken);

            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }
    }
}
