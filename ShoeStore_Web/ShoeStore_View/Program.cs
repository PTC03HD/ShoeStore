using Htmx.TagHelpers;
using ShoeStore_View.Handlers;
using ShoeStore_View.Services.CallApi;
using ShoeStore_View.Services.Cookie;

namespace ShoeStore_View
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var baseApiAddress = "https://localhost:7238/api";
            // Add services to the container.
            builder.Services.AddRazorPages().AddSessionStateTempDataProvider();

            builder.Services.AddTransient<ICookieServices, CookieServices>();


            builder.Services.AddRefitService<IAuthenticateServices>(baseApiAddress);
            builder.Services.AddRefitService<IUserServices>(baseApiAddress);
            builder.Services.AddRefitService<IProductServices>(baseApiAddress);
            builder.Services.AddRefitService<IBrandServices>(baseApiAddress);
            builder.Services.AddRefitService<ICategoryServices>(baseApiAddress);
            builder.Services.AddRefitService<IBillServices>(baseApiAddress);
            builder.Services.AddRefitService<IVariantServices>(baseApiAddress);
            builder.Services.AddRefitService<IVariantOptionServices>(baseApiAddress);
            builder.Services.AddRefitService<IProductItemServices>(baseApiAddress);
            builder.Services.AddRefitService<IAddressesServices>(baseApiAddress);
            builder.Services.AddRefitService<IDiscountServices>(baseApiAddress);

            builder.Services.AddTransient<AuthenticationDelegatingHandler>();
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddTransient<ICookieServices, CookieServices>();
            builder.Services.AddTransient<AuthenticationDelegatingHandler>();
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddSession();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseMiddleware<AuthenticationMiddleware>();
            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();
            app.MapHtmxAntiforgeryScript();
            app.MapRazorPages();
            app.UseSession();

            app.Run();
        }
    }
}