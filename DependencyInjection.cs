
using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using E_Commerce.Authentication;
using E_Commerce.Authentication.Filters;
using E_Commerce.OpenApiTransformers;
using E_Commerce.Services;
using E_Commerce.Settings;
using FluentValidation.AspNetCore;
using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;

using Microsoft.IdentityModel.Tokens;
using System.Reflection;
using System.Text;

namespace E_Commerce
{
    public static  class DependencyInjection
    {
        public static IServiceCollection AddDependencies ( this IServiceCollection services , IConfiguration configuration)
        {
            services.AddControllers();


            services.AuthConfig(configuration);

            var connectionString = configuration.GetConnectionString("DefaultConnection") ??
                 throw new InvalidOperationException("connection string 'DefaultConnection' Not Found ");

             services.AddDbContext<ApplicationDbContext>(options =>
                 options.UseSqlServer(connectionString));

            //services.AddIdentityApiEndpoints<Users>()
            //  .AddRoles<ApplicationRole>()
            //  .AddEntityFrameworkStores<ApplicationDbContext>()
            //  .AddDefaultTokenProviders();

            services.Configure<MailSettings>(
                         configuration.GetSection("MailSettings"));

            services//.AddScalerConfig()
                    .AddMapsterConfig()
                    .AddFluentValidationconfig();


            services.AddScoped<ICategoriesService, CategoriesService>();
            services.AddScoped<IProductsService, ProductsService>();
            services.AddScoped<ICategoryRepository , CategoryRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IOrdersService, OrdersService>();
            services.AddScoped<ICartItemsRepository, CartItemsRepository>();
            services.AddScoped<ICartItemsService, CartItemsService>();
            services.AddScoped<IAuthService, AuthService>();

            services.AddSingleton<IEmailService, EmailService>();
           
            services.AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1,0);
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.ReportApiVersions = true;
                options.ApiVersionReader = new HeaderApiVersionReader("x-api-version");

                //options.ApiVersionReader = new QueryStringApiVersionReader("api-version");
                //options.ApiVersionReader = new MediaTypeApiVersionReader("x-api-version");
            }).AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'V";
                options.SubstituteApiVersionInUrl = true;
            });
            services
                 .AddEndpointsApiExplorer()
                  .AddOpenApiServices();

            return services; 

        }

        private static IServiceCollection AddOpenApiServices(this IServiceCollection services)
        {
            var serviceProvider = services.BuildServiceProvider();
            var apiVersionDescriptionProvider = serviceProvider.GetRequiredService<IApiVersionDescriptionProvider>();
            Console.WriteLine($"count = {apiVersionDescriptionProvider.ApiVersionDescriptions.Count}");

            foreach (var description in apiVersionDescriptionProvider.ApiVersionDescriptions)
            {
                services.AddOpenApi(description.GroupName, options =>
                {
                    options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
                    options.AddDocumentTransformer(new ApiVersioningTransformer(description));
                });
            }

            return services;
        }
       
        public static IServiceCollection AddMapsterConfig(this IServiceCollection services)
        {
            var mapConfig = TypeAdapterConfig.GlobalSettings;
            mapConfig.Scan(Assembly.GetExecutingAssembly());
            services.AddSingleton<IMapper>(new Mapper(mapConfig));

            return services;
        }
        public static IServiceCollection AddFluentValidationconfig(this IServiceCollection services)
        {
            services.AddFluentValidationAutoValidation()
                .AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            return services;
        }

        public static IServiceCollection AuthConfig(this IServiceCollection services , IConfiguration configuration)
        {

            services.AddIdentity<Users, ApplicationRole>()
             .AddEntityFrameworkStores<ApplicationDbContext>()
             .AddDefaultTokenProviders();

            services.AddTransient<IAuthorizationHandler, PermissionAuthorizationHandler>();
            services.AddTransient<IAuthorizationPolicyProvider, PermissionAuthorizationPolicyProvider>();

            services.AddSingleton<IJwtProvider, JwtProvider>();

            // services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
            services.AddOptions<JwtOptions>()
             .BindConfiguration(JwtOptions.SectionName)
             .ValidateDataAnnotations()
             .ValidateOnStart();

            var jwtSettings = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>();

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
                .AddJwtBearer(o =>
                {
                    o.SaveToken = true;
                    o.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings?.Key!)),
                        ValidIssuer = jwtSettings?.Issuer,
                        ValidAudience = jwtSettings?.Audience
                    };
                });

            services.Configure<IdentityOptions>(options =>
            {
                options.Password.RequiredLength = 8;
                options.SignIn.RequireConfirmedEmail = true;
                options.User.RequireUniqueEmail = true;
            });

            return services;
        }

    }
}
