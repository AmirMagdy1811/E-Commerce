
namespace E_Commerce.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ProductsController(IProductsService productsService) : ControllerBase
    {
        private readonly IProductsService _productsService = productsService;

        [HttpGet("")]
       
        public async Task<IActionResult> GetAllAsync([FromQuery] string? search , CancellationToken cancellationToken)
        {
            var result = await _productsService.GetAllAsync(search ,cancellationToken);

            return Ok(result);
        }

        [HttpGet("{id}")]
        [HasPermission(Permissions.GetProducts)]
        public async Task<IActionResult> GetAsync([FromRoute] int id, CancellationToken cancellationToken)
        {
            var result = await _productsService.GetAsync(id, cancellationToken);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();

        }
        [HttpPost("")]
        [HasPermission(Permissions.AddProducts)]
        public async Task<IActionResult> AddAsync([FromBody] ProductRequest request, CancellationToken cancellationToken)
        {

            var result = await _productsService.AddAsync(request, cancellationToken);

            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPut("{id}/toggle_status")]
        [HasPermission(Permissions.UpdateProducts)]
        public async Task<IActionResult> ToggleStatus([FromRoute] int id, CancellationToken cancellation)
        {
            var result = await _productsService.ToggleIsActiveAsync(id, cancellation);
            return result.IsSuccess ? NoContent() : result.ToProblem();
        }

        [HttpPut("{id}")]
        [HasPermission(Permissions.UpdateProducts)]
        public async Task<IActionResult> UpdateAsync([FromRoute] int id, [FromBody] ProductRequest request, CancellationToken cancellationToken)
        {
            var result = await _productsService.UpdateAsync(id, request, cancellationToken);

            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }
    }
}
