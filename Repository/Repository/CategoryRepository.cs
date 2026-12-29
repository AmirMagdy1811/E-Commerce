using E_Commerce.Errors;
using E_Commerce.Repository.IRepository;
using Mapster;

namespace E_Commerce.Repository.Repository
{
    public class CategoryRepository(ApplicationDbContext context) : ICategoryRepository
    {
        private readonly ApplicationDbContext _context = context;

       

        public async Task<IEnumerable<Categories>> GetAllAsync(CancellationToken cancellation = default)
        {
            return await _context.Categories.AsNoTracking().Include(x=>x.Products).ToListAsync(cancellation);
        }

        public async Task<Result<Categories>> GetAsync(int id , CancellationToken cancellation = default)
        {
            var categoryId =await FindId(id);
            if (categoryId is null)
                return Result.Failure<Categories>(CategoriesError.CategoryNotFound);
            var category = await _context.Categories
                .Include(x=>x.Products.Where(x=>x.IsActive==true))
                .AsNoTracking()
               .SingleOrDefaultAsync(x => x.Category_id == categoryId.Value, cancellation);
            return Result.Success(category!);
        }

        public async Task<Result<Categories>> AddAsync(CategoriesRequest request, CancellationToken cancellation = default)
        {
            var IsExisted = await IsExistedName(request.Name);
            if(IsExisted)
                return Result.Failure<Categories>(CategoriesError.DuplicatedNameCategory);

            var category = request.Adapt<Categories>();

            await _context.AddAsync(category, cancellation);
            await _context.SaveChangesAsync(cancellation);

       
            return Result.Success(category);
        }

        public async Task<Result<Categories>> UpdateAsync(int id, CategoriesRequest request, CancellationToken cancellation = default)
        {
          
            var category = await _context.Categories.AnyAsync(x => x.Name == request.Name && x.Category_id != id);
            if(category)
                return Result.Failure<Categories>(CategoriesError.DuplicatedNameCategory);

            var currentCategory = await _context.Categories.FindAsync(id, cancellation);
            if(currentCategory is null)
                return Result.Failure<Categories>(CategoriesError.DuplicatedNameCategory);

            currentCategory = request.Adapt(currentCategory);
            await _context.SaveChangesAsync(cancellation);

            return Result.Success(currentCategory);

        }

        private async Task<int?> FindId(int id)
        {
            var IsExisted = await _context.Categories.FindAsync(id);
            if (IsExisted is null)
                return null;
          
            return (id);
        }

   
        private async Task<bool> IsExistedName(string name)
        {
            return  await _context.Categories.AnyAsync(x => x.Name == name);
            

        }

       

        //private  async Task<Result<int>> FindId (int id )
        //{
        //    var IsExisted = await _context.Categories.FindAsync(id);
        //    if(IsExisted is null)
        //        return Result.Failure<int>(CategoriesError.CategoryNotFound);
        //   // var result = Result.Success(id);

        //    return Result.Success(id);
        //}

        //private async Task<Result<bool>> AnyId (CategoriesRequest request )
        //{
        //    var IsExistedName = await _context.Categories.AnyAsync(x => x.Name == request.Name);
        //    if (IsExistedName)
        //        return Result.Failure<bool>(CategoriesError.DuplicatedNameCategory);

        //    return Result.Success(false);

        //}


    }
}
