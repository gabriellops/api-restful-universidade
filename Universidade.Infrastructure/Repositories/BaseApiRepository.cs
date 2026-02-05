using System.ComponentModel.DataAnnotations;
using System.Net.Http.Formatting;
using System.Net.Http.Json;


namespace Universidade.Infrastructure.Repositories
{
    public class BaseApiRepository
    {
        public readonly HttpClient _httpClient;

        public BaseApiRepository(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<T> GetAsync<T>(string url)
        {
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                await TratarErroAsync(response);

            return await ReadAsync<T>(response);
        }

        public async Task<string> GetAsync(string url)
        {
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                await TratarErroAsync(response);

            return await response.Content.ReadAsStringAsync();
        }

        public async Task<T> PostAsJsonAsync<T>(string url, object objeto)
        {
            var response = await _httpClient.PostAsJsonAsync(url, objeto);

            if (!response.IsSuccessStatusCode)
                await TratarErroAsync(response);

            return await ReadAsync<T>(response);
        }

        public async Task<T> PostAsContentAsync<T>(string uri, HttpContent httpContent)
        {
            var response = await _httpClient.PostAsync(uri, httpContent);

            if (!response.IsSuccessStatusCode)
                await TratarErroAsync(response);

            return await ReadAsync<T>(response);
        }

        public async Task PatchAsJsonNoContentAsync(string uri, object objeto)
        {
            var content = new ObjectContent<object>(objeto, new JsonMediaTypeFormatter());
            var response = await _httpClient.PatchAsync(uri, content);

            if (!response.IsSuccessStatusCode)
                await TratarErroAsync(response);
        }

        public async Task DeleteAsync(string uri)
        {
            var response = await _httpClient.DeleteAsync(uri);

            if (!response.IsSuccessStatusCode)
                await TratarErroAsync(response);
        }

        private async Task TratarErroAsync(HttpResponseMessage response)
        {
            var body = await ReadAsync<string>(response);

            if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                throw new UnauthorizedAccessException($"Usuário sem acesso. {body}");
            if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                throw new ValidationException(body);
            else
                throw new Exception($"Erro ao fazer a requisição. StatusCode: {response.StatusCode} {body}");
        }

        private async Task<T> ReadAsync<T>(HttpResponseMessage response)
        {
            return await response.Content.ReadAsAsync<T>();
        }
    }
}