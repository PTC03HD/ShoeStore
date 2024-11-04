using GenericRepository.DbContext_;
using GenericRepository.GenericRepository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ShoeStore_Api.Repositories;
using System.Text;
using ShoeStore_Api.Models.Tables;
using ShoeStore_Api.Services.Users;
using Microsoft.OpenApi.Models;
using ShoeStore_Api.Services.InvalidateTokens;
using ShoeStore_Api.Services.Mail;
using ShoeStore_Api.Models.Entity.Mail;
using ShoeStore_Api.Services.Brands;
using ShoeStore_Api.Services.Products;
using ShoeStore_Api.Services.Variants;
using ShoeStore_Api.Services.VariantOptions;
using ShoeStore_Api.Services.ProductItems;



using ShoeStore_Api.Repositories.Users;

namespace ShoeStore_Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            ConfigurationManager configuration = builder.Configuration;

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<Ecommerce_DBContext>(options =>
                                            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));
            builder.Services.AddTransient(typeof(IGenericRepository<,>), typeof(GenericRepository<,>));
            builder.Services.AddTransient<IDbContext, Ecommerce_DBContext>();

            builder.Services.AddTransient<IUserServices, UserServices>();
            builder.Services.AddTransient<IProductServices, ProductServices>();
            builder.Services.AddTransient<IInvalidateTokenServices, InvalidateTokenServices>();
            builder.Services.AddTransient<IBrandServices, BrandServices>();
            builder.Services.AddTransient<IVariantServices, VariantService>();
            builder.Services.AddTransient<IVariantOptionServices, VariantOptionServices>();
            builder.Services.AddTransient<IProductItemServices, ProductItemServices>();

            builder.Services.AddTransient<ICategoryServices, CategoryServices>();

            builder.Services.Configure<EmailSettings>(configuration.GetSection("EmailSettings"));
            builder.Services.AddTransient<IMailServices,MailServices>();
            builder.Services.AddTransient<IAddressServices, AddressServices>();

            builder.Services.AddTransient<IDiscountServices, DiscountServices>();
            
            builder.Services.AddTransient<IBillItemServices, BillItemServices>();
            builder.Services.AddTransient<IDiscountServices,DiscountServices>();
            builder.Services.AddTransient<ProductDiscountRepository>();






            builder.Services.AddTransient<IDiscountServices,DiscountServices>();






            builder.Services.AddTransient<IDiscountServices,DiscountServices>();






            builder.Services.AddTransient<IDiscountServices,DiscountServices>();







            builder.Services.AddTransient<IDiscountServices,DiscountServices>();






            builder.Services.AddTransient<IDiscountServices,DiscountServices>();
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.SaveToken = true;
                options.RequireHttpsMetadata = false;
                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ClockSkew = TimeSpan.Zero,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:Secret"]))
                };
            });

            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "Demo API", Version = "v1" });
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter your bearer token (JWT) here."
                });
                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        new string[] {}
                    }
                });
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseHttpsRedirection();


            app.MapControllers();

            app.Run();
        }
    }
}
