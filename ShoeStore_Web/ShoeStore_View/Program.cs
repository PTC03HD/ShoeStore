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
            builder.Services.AddRefitClient<IAuthenticateServices>(new RefitSettings
            {
                ContentSerializer = new NewtonsoftJsonContentSerializer(new JsonSerializerSettings
                {
                    ContractResolver = new CamelCasePropertyNamesContractResolver(),
                    NullValueHandling = NullValueHandling.Ignore
                })

            }).ConfigureHttpClient(c =>{ c.BaseAddress = new Uri("https://localhost:7238/api");});
            builder.Services.AddRefitClient<IUserServices>(new RefitSettings
            {
                ContentSerializer = new NewtonsoftJsonContentSerializer(new JsonSerializerSettings
                {
                    ContractResolver = new CamelCasePropertyNamesContractResolver(),
                    NullValueHandling = NullValueHandling.Ignore
                })
			builder.Services.AddRefitService<IAuthenticateServices>("https://localhost:7238/api");
			builder.Services.AddRefitService<IProductServices>("https://localhost:7238/api");
			builder.Services.AddRefitService<IBrandServices>("https://localhost:7238/api");
			builder.Services.AddRefitService<ICategoryServices>("https://localhost:7238/api");

			builder.Services.AddTransient<AuthenticationDelegatingHandler>();
			builder.Services.AddHttpContextAccessor();
			builder.Services.AddTransient<ICookieServices, CookieServices>();
            }).ConfigureHttpClient(c => { c.BaseAddress = new Uri("https://localhost:7238/api"); });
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