using System.Net.Http;
using System.Threading.Tasks;

namespace SimplyScalable.Core.Contracts;

/// <summary>
/// Very small HTTP client adapter for platform code that needs typed requests/responses.
/// Implementations may wrap HttpClient and helper methods.
/// </summary>
public interface IHttpClientAdapter
{
    Task<T?> GetJsonAsync<T>(string requestUri);

    Task<TResponse?> PostJsonAsync<TRequest, TResponse>(string requestUri, TRequest content);
}
