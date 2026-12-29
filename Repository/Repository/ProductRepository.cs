using E_Commerce.Errors;
using Mapster;

namespace E_Commerce.Repository.Repository
{
    public class ProductRepository(ApplicationDbContext context) : IProductRepository
    {
        private readonly ApplicationDbContext _context = context;

       
        public async Task<IEnumerable<Products>> GetAllAsync( string ? search=null,CancellationToken cancellation = default)
        {

            var query = _context.Products
                  .AsNoTracking()
                  .Where(x => x.IsActive == true);


            if (search is not null && search.ToLower() != "")
                query = _context.Products
               .AsNoTracking()
               .Where(x =>
                      x.IsActive == true && (x.Name.ToLower().Contains(search.ToLower()) ||
                      x.Description.ToLower().Contains(search.ToLower())));

            var result = await query.ToListAsync(cancellation);

            return result;

        }

        public async Task<Result<Products>> GetAsync(int id, CancellationToken cancellation = default)
        {
            var product = await FindId(id);
            if (product is null)
                return Result.Failure<Products>(ProductsError.ProductNotFound);
            var result = await _context.Products.SingleOrDefaultAsync(x=>x.Product_id==id);
            return Result.Success(result!);
        }

        public async Task<Result<Products>> AddAsync(ProductRequest request, CancellationToken cancellation = default)
        {
            var Product = await IsExistedName(request.Name);
            if(Product)
                return Result.Failure<Products>(ProductsError.DuplicatedNameProduct);
            var result = request.Adapt<Products>();
            await _context.Products.AddAsync(result, cancellation);
            await _context.SaveChangesAsync(cancellation);
            return Result.Success(result);
        }

        public async Task<Result<Products>> UpdateAsync(int id, ProductRequest request, CancellationToken cancellation = default)
        {
            var IsNameExisted = await _context.Products
                .AnyAsync(x=>x.Name==request.Name && x.Product_id !=id );
            if (IsNameExisted)
                return Result.Failure<Products>(ProductsError.DuplicatedNameProduct);

            var currentProduct = await _context.Products.FindAsync(id, cancellation);
            if(currentProduct is null)
                return Result.Failure<Products>(ProductsError.ProductNotFound);

            currentProduct = request.Adapt(currentProduct);
            await _context.SaveChangesAsync(cancellation);

            return Result.Success(currentProduct);
        }

        public async Task<Result> ToggleIsActiveAsync(int id, CancellationToken cancellationToken = default)
        {
            var result = await FindId(id);
            if (result is null)
                return Result.Failure(ProductsError.ProductNotFound);
            var Product = await _context.Products.SingleOrDefaultAsync(x => x.Product_id == id);

            Product!.IsActive = !Product.IsActive;

            await _context.SaveChangesAsync(cancellationToken);

            return Result.Success();
        }

        private async Task<int?> FindId(int id)
        {
            var IsExisted = await _context.Products.FindAsync(id);
            if (IsExisted is null)
                return null;

            return (id);
        }


        private async Task<bool> IsExistedName(string name)
        {
            return await _context.Products.AnyAsync(x => x.Name == name);


        }

       
    }
}
