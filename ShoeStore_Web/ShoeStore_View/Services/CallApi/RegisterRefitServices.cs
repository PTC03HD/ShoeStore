using Newtonsoft.Json.Serialization;
using Newtonsoft.Json;
using Refit;

namespace ShoeStore_View.Services.CallApi
{
    public static class RegisterRefitServices
    {
		public static void AddRefitService<TInterface>(this IServiceCollection services, string baseAddress) where TInterface : class
		{
			services.AddRefitClient<TInterface>(new RefitSettings
			{
				ContentSerializer = new NewtonsoftJsonContentSerializer(new JsonSerializerSettings
				{
					ContractResolver = new CamelCasePropertyNamesContractResolver(),
					NullValueHandling = NullValueHandling.Ignore
				})
			}).ConfigureHttpClient(c => { c.BaseAddress = new Uri(baseAddress); });
		}
	}
}
