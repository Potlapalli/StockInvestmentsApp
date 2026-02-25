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
using Newtonsoft.Json;
using StockInvestmentsUI.Contracts;

namespace StockInvestmentsUI.Services
{
    public class RepositoryBase<T> : IRepositoryBase<T> where T : class
    {
        protected readonly HttpClient _client;
        private readonly TokenService _tokenService;

        public RepositoryBase(IHttpClientFactory factory, TokenService tokenService)
        {
            _client = factory.CreateClient("ApiClient");
            _tokenService = tokenService;
        }
        public async Task<T> Get(string url, string id)
        {
           // var request = new HttpRequestMessage(HttpMethod.Get, url + id);

          //  var client = _client.CreateClient("ApiClient");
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
            if (!string.IsNullOrEmpty(_tokenService.AccessToken))
            {
                _client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", _tokenService.AccessToken);
            }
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
           // var request = new HttpRequestMessage(HttpMethod.Post, url);
            if (obj == null)
                return false;

           // request.Content = new StringContent(JsonConvert.SerializeObject(obj), Encoding.UTF8, "application/json");

         //   var client = _client.CreateClient();
            HttpResponseMessage response = await _client.PostAsJsonAsync(url, obj);
            if (response.StatusCode == HttpStatusCode.Created)
                return true;

            return false;
        }

        public async Task<bool> Update(string url, string id, T obj)
        {
           // var request = new HttpRequestMessage(HttpMethod.Put, url + id);
            if (obj == null)
                return false;

          //  request.Content = new StringContent(JsonConvert.SerializeObject(obj), Encoding.UTF8, "application/json");

           // var client = _client.CreateClient();
            HttpResponseMessage response = await _client.PutAsJsonAsync($"{url}{id}", obj);
            if (response.StatusCode == HttpStatusCode.NoContent)
                return true;

            return false;
        }

        public async Task<bool> Delete(string url, string id)
        {
            if (string.IsNullOrEmpty(id))
                return false;

           // var request = new HttpRequestMessage(HttpMethod.Delete, url + id);

           // var client = _client.CreateClient();
            HttpResponseMessage response = await _client.DeleteAsync($"{url}{id}");
            if (response.StatusCode == HttpStatusCode.NoContent)
                return true;

            return false;
        }
    }
}
