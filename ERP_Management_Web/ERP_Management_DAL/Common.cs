using Microsoft.AspNetCore.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;


namespace ERP_Management_DAL
{
    public class Common
    {
        public interface IBaseApiService
        {
            Task<T?> GetAsync<T>(string endpoint);
            Task<TResponse?> PostAsync<TRequest, TResponse>(string endpoint, TRequest data);
            Task<bool> PutAsync<T>(string endpoint, T data);
            Task<bool> DeleteAsync(string endpoint);
        }

        public class BaseApiService : IBaseApiService
        {
            private readonly HttpClient _httpClient;
            private readonly IHttpContextAccessor _httpContextAccessor;

            public BaseApiService(HttpClient httpClient, IHttpContextAccessor httpContextAccessor)
            {
                _httpClient = httpClient;
                _httpContextAccessor = httpContextAccessor;
            }

            /// <summary>
            /// Hàm hỗ trợ gán Token vào Header trước khi gọi API
            /// </summary>
            private void AddAuthorizationHeader()
            {
                // Giả sử Token được lưu trong Session hoặc Claim sau khi login
                var token = _httpContextAccessor.HttpContext?.Session.GetString("JWToken");

                if (!string.IsNullOrEmpty(token))
                {
                    _httpClient.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Bearer", token);
                }
            }

            public async Task<T?> GetAsync<T>(string endpoint)
            {
                try
                {
                    //AddAuthorizationHeader();
                    return await _httpClient.GetFromJsonAsync<T>(endpoint);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"API Error GET: {ex.Message}");
                    return default;
                }
            }

            public async Task<TResponse?> PostAsync<TRequest, TResponse>(string endpoint, TRequest data)
            {
                try
                {
                    AddAuthorizationHeader();
                    var response = await _httpClient.PostAsJsonAsync(endpoint, data);

                    if (response.IsSuccessStatusCode)
                    {
                        return await response.Content.ReadFromJsonAsync<TResponse>();
                    }
                    return default;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"API Error POST: {ex.Message}");
                    return default;
                }
            }

            public async Task<bool> PutAsync<T>(string endpoint, T data)
            {
                //AddAuthorizationHeader();
                var response = await _httpClient.PutAsJsonAsync(endpoint, data);
                return response.IsSuccessStatusCode;
            }

            public async Task<bool> DeleteAsync(string endpoint)
            {
                //AddAuthorizationHeader();
                var response = await _httpClient.DeleteAsync(endpoint);
                return response.IsSuccessStatusCode;
            }
        }

    }

    // Add this static helper class to provide GetString for ISession
    public static class SessionExtensions
    {
        public static string? GetString(this ISession session, string key)
        {
            if (session.TryGetValue(key, out var data))
            {
                return Encoding.UTF8.GetString(data);
            }
            return null;
        }
    }
}
