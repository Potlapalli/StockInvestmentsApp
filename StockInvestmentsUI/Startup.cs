using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using StockInvestmentsUI.Contracts;
using StockInvestmentsUI.Services;
using Blazored.Toast;
using StockInvestmentsUI.Handlers;
using StockInvestmentsUI.Models;

namespace StockInvestmentsUI
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        // For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=398940
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddDistributedMemoryCache();
           // services.AddSession();
          //  services.AddHttpContextAccessor();
            services.AddScoped<TokenService>();
            services.AddScoped<TokenHandler>();
            services.AddRazorPages();
            services.AddServerSideBlazor();
            services.AddBlazoredToast();
            // services.AddHttpClient<ISoldPositionRepository, SoldPositionRepository>().AddHttpMessageHandler<TokenHandler>();
            //  services.AddHttpClient<IRepositoryBase<SoldPosition>, RepositoryBase<SoldPosition>>().AddHttpMessageHandler<TokenHandler>();
            //  services.AddHttpClient<IRepositoryBase<CurrentPosition>, RepositoryBase<CurrentPosition>>().AddHttpMessageHandler<TokenHandler>();
            // services.AddHttpClient<IRepositoryBase<ClosedPosition>, RepositoryBase<ClosedPosition>>().AddHttpMessageHandler<TokenHandler>();
            // services.AddHttpClient<IRepositoryBase<StockEarning>, RepositoryBase<StockEarning>>().AddHttpMessageHandler<TokenHandler>();
            // services.AddHttpClient("ApiClient").AddHttpMessageHandler<TokenHandler>();
            services.AddHttpClient("ApiClient");
            services.AddScoped<ICurrentPositionRepository, CurrentPositionRepository>();
            services.AddScoped<ISoldPositionRepository, SoldPositionRepository>();
            services.AddScoped<IClosedPositionRepository, ClosedPositionRepository>();
            services.AddScoped<IStockEarningRepository, StockEarningRepository>();
            services.AddScoped<IRegistrationRepository, RegistrationRepository>();
            services.AddScoped(typeof(IRepositoryBase<>), typeof(RepositoryBase<>));
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

          //  app.UseSession();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapBlazorHub();
                endpoints.MapFallbackToPage("/_Host");
            });
        }
    }
}
