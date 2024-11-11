using Refit;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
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

			// Add services to the container.
			builder.Services.AddRazorPages();

            builder.Services.AddTransient<ICookieServices, CookieServices>();
            
            
			builder.Services.AddRefitService<IAuthenticateServices>("https://localhost:7238/api");
			builder.Services.AddRefitService<IUserServices>("https://localhost:7238/api");
			builder.Services.AddRefitService<IProductServices>("https://localhost:7238/api");
			builder.Services.AddRefitService<IBrandServices>("https://localhost:7238/api");
			builder.Services.AddRefitService<ICategoryServices>("https://localhost:7238/api");
			builder.Services.AddRefitService<IBillServices>("https://localhost:7238/api");
			builder.Services.AddRefitService<IProductItemServices>("https://localhost:7238/api");
			builder.Services.AddRefitService<ICartServices>("https://localhost:7238/api");
			builder.Services.AddRefitService<IAddressServices>("https://localhost:7238/api");

			builder.Services.AddTransient<AuthenticationDelegatingHandler>();
			builder.Services.AddHttpContextAccessor();
			builder.Services.AddTransient<ICookieServices, CookieServices>();
            builder.Services.AddTransient<AuthenticationDelegatingHandler>();
            builder.Services.AddHttpContextAccessor();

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

			app.MapRazorPages();

			app.Run();
		}
	}
}