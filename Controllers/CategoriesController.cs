
namespace E_Commerce.Controllers
{
    [Route("[controller]")]
    [ApiController]
   // [Authorize]


    public class CategoriesController(ICategoriesService categoriesService) : ControllerBase
    {
        private readonly ICategoriesService _categoriesService = categoriesService;


        [HttpGet("")]
        [HasPermission(Permissions.GetCategories)]
        public async Task<IActionResult> GetAllAsync(CancellationToken cancellation)
        {
            var result = await _categoriesService.GetAllAsync(cancellation);
            return Ok(result);
        }

        [HttpGet("{id}")]
        [HasPermission(Permissions.GetCategories)]
        public async Task<IActionResult> GetAsync([FromRoute] int id, CancellationToken cancellation)
        {
            var result = await _categoriesService.GetAsync(id, cancellation);
            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }
        [HttpPost("")]
        [HasPermission(Permissions.AddCategories)]
        public async Task<IActionResult> AddAsync([FromBody] CategoriesRequest request, CancellationToken cancellationToken)
        {
            var result = await _categoriesService.AddAsync(request, cancellationToken);

            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

        [HttpPut("{id}")]
        [HasPermission(Permissions.UpdateCategories)]
        public async Task<IActionResult> UpdateAsync([FromRoute] int id ,[FromBody] CategoriesRequest request, CancellationToken cancellationToken)
        {
            var result = await _categoriesService.UpdateAsync(id , request, cancellationToken);

            return result.IsSuccess ? Ok(result.Value) : result.ToProblem();
        }

    }
}
