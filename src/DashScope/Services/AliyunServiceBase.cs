using DashScope.Models;
using DashScope.Options;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace DashScope.Services
{
    internal abstract class AliyunServiceBase
    {
        private IOptionsMonitor<DashScopeOptions> OptionsMonitor { get; }
        protected JsonSerializerOptions SerializerOptions { get; }

        protected DashScopeOptions Options => OptionsMonitor.CurrentValue;
        protected AliyunServiceBase(IOptionsMonitor<DashScopeOptions> optionsMonitor)
        {
            OptionsMonitor = optionsMonitor;
            SerializerOptions=new JsonSerializerOptions(JsonSerializerDefaults.Web) { 
                PropertyNamingPolicy=JsonNamingPolicy.SnakeCaseLower,
                DefaultIgnoreCondition= System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            };
        }


        protected HttpClient CreateHttpClient() { 
            var httpClient = new HttpClient() {
                BaseAddress=new Uri(DashScopeConsts.BaseUrl) 
            };
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Options.ApiKey);
            httpClient.Timeout = TimeSpan.FromSeconds(10);
            return httpClient;
        }


        protected async Task<T> GetAsync<T>(string url,Action<HttpClient> preRequest = null)
        {
            using var httpClient = CreateHttpClient();
            preRequest?.Invoke(httpClient);
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("pplication/json"));
            using var requestMessage = new HttpRequestMessage(HttpMethod.Get,url);
            using var responseMessage = await httpClient.SendAsync(requestMessage);
            responseMessage.EnsureSuccessStatusCode();
            var responseJson = await responseMessage.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<T>(responseJson, SerializerOptions);
            return result;
        }
        protected async Task<T> PostAsync<T>(string url, object request)
        {
            using var httpClient = CreateHttpClient();
            foreach (var requestHeader in request.GetType().GetCustomAttributes<RequestHeaderAttribute>())
                httpClient.DefaultRequestHeaders.Add(requestHeader.Key, requestHeader.Value);
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("pplication/json"));
            var json = JsonSerializer.Serialize(request, SerializerOptions);
            using var content = new StringContent(json, Encoding.UTF8, "application/json");
            using var response = await httpClient.PostAsync(url, content);
            response.EnsureSuccessStatusCode();
            var responseJson = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<T>(responseJson, SerializerOptions);
            return result;
        }

        protected async IAsyncEnumerable<T> SSEPostAsync<T>(string url, object request)
        {
            using var httpClient = CreateHttpClient();
            httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("text/event-stream"));
            var json = JsonSerializer.Serialize(request, SerializerOptions);
            using var content = new StringContent(json, Encoding.UTF8, "application/json");
            content.Headers.Add("X-DashScope-SSE", "enable");
            using var response = await httpClient.PostAsync(url, content);
            response.EnsureSuccessStatusCode();
            var stream = await response.Content.ReadAsStreamAsync();
            using var reader = new StreamReader(stream);
            while (!reader.EndOfStream)
            {
                var line = await reader.ReadLineAsync();
                if (line.StartsWith("data:"))
                {
                    var responseJson = line.Substring(5);
                    var result = JsonSerializer.Deserialize<T>(responseJson, SerializerOptions);
                    yield return result;
                }
            }
        }
    }
}
