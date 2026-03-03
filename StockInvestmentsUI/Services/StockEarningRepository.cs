using Microsoft.AspNetCore.Http;
using StockInvestmentsUI.Contracts;
using StockInvestmentsUI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace StockInvestmentsUI.Services
{
    public class StockEarningRepository : RepositoryBase<StockEarning>, IStockEarningRepository
    {
       // private readonly IHttpClientFactory _client;

        public StockEarningRepository(IHttpClientFactory client, IHttpContextAccessor httpContextAccessor) : base(client, httpContextAccessor)
        {
          //  _client = client;
        }
    }
}
