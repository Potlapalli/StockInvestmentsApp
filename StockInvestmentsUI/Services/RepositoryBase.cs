using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using StockInvestmentsUI.Contracts;
using Microsoft.AspNetCore.Authentication;

namespace StockInvestmentsUI.Services
{
    public class RepositoryBase<T> : IRepositoryBase<T> where T : class
    {
        protected readonly HttpClient _client;
        protected readonly IHttpContextAccessor _httpContextAccessor;

        public RepositoryBase(IHttpClientFactory factory, IHttpContextAccessor httpContextAccessor)
        {
            _client = factory.CreateClient("ApiClient");
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<T> Get(string url, string id)
        {
            HttpResponseMessage response = await _client.GetAsync($"{url}{id}");
            if (response.StatusCode == HttpStatusCode.OK)
            {
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<T>(content);
            }

            return null;
        }

        public async Task<IList<T>> Get(string url)
        {
            var accessToken = await _httpContextAccessor.HttpContext.GetTokenAsync("access_token");
            _client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", accessToken);
            
            HttpResponseMessage response = await _client.GetAsync(url);
            if (response.StatusCode == HttpStatusCode.OK)
            {
                var content = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<IList<T>>(content);
            }

            return null;
        }

        public virtual async Task<bool> Create(string url, T obj)
        {
            if (obj == null)
                return false;

            HttpResponseMessage response = await _client.PostAsJsonAsync(url, obj);
            if (response.StatusCode == HttpStatusCode.Created)
                return true;

            return false;
        }

        public async Task<bool> Update(string url, string id, T obj)
        {
            if (obj == null)
                return false;

            HttpResponseMessage response = await _client.PutAsJsonAsync($"{url}{id}", obj);
            if (response.StatusCode == HttpStatusCode.NoContent)
                return true;

            return false;
        }

        public async Task<bool> Delete(string url, string id)
        {
            if (string.IsNullOrEmpty(id))
                return false;

            HttpResponseMessage response = await _client.DeleteAsync($"{url}{id}");
            if (response.StatusCode == HttpStatusCode.NoContent)
                return true;

            return false;
        }
    }
}
