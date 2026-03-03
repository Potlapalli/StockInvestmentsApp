using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using StockInvestmentsUI.Contracts;
using StockInvestmentsUI.Models;
namespace StockInvestmentsUI.Services
{
    public class RegistrationRepository : RepositoryBase<RegisterModel>, IRegistrationRepository
    {
       // private readonly IHttpClientFactory _client;

        public RegistrationRepository(IHttpClientFactory client, IHttpContextAccessor httpContextAccessor) : base(client, httpContextAccessor)
        {
           // _client = client;
        }

        //public override async Task<bool> Create(string url, RegisterModel obj)
        //{
        //    if (obj == null)
        //        return false;

        //    var dto = new
        //    {
        //        email = obj.Email,
        //        password = obj.Password,
        //        role = obj.Role.ToString()   
        //    };

        //    HttpResponseMessage response = await _client.PostAsJsonAsync(url, obj);
        //    if (response.StatusCode == HttpStatusCode.Created)
        //        return true;

        //    return false;
        //}
    }
}
