using Newtonsoft.Json.Serialization;
using Newtonsoft.Json;
using Refit;
using ShoeStore_View.Handlers;

namespace ShoeStore_View.Services.CallApi
{
    public static class RegisterRefitServices
    {
		public static void AddRefitService<TInterface>(this IServiceCollection services, string baseAddress)
			where TInterface : class
		{
			services.AddHttpClient<TInterface>(client =>
			{
				client.BaseAddress = new Uri(baseAddress);
			})
			.AddHttpMessageHandler<AuthenticationDelegatingHandler>()
			.ConfigureHttpClient(c =>
			{
				c.Timeout = TimeSpan.FromMinutes(30);
			})
			.SetHandlerLifetime(TimeSpan.FromMinutes(5))
			.AddTypedClient(client =>
			{
				return RestService.For<TInterface>(client);
			});
			services.AddSingleton(new RefitSettings
			{
				ContentSerializer = new NewtonsoftJsonContentSerializer(new JsonSerializerSettings
				{
					ContractResolver = new CamelCasePropertyNamesContractResolver(),
					NullValueHandling = NullValueHandling.Ignore
				})
			});
		}
	}
}
