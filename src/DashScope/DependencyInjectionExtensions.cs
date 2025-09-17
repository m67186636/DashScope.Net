using DashScope.Options;
using DashScope.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DashScope
{
    public static class DependencyInjectionExtensions
    {
        public static IServiceCollection AddDashScope(this IServiceCollection services, Action<DashScopeOptions> configureOptions)
        {
            if (services == null) throw new ArgumentNullException(nameof(services));
            if (configureOptions == null) throw new ArgumentNullException(nameof(configureOptions));            
            services.Configure(configureOptions);
            services.AddSingleton<IChatService, ChatService>();
            return services;
        }
    }
}
