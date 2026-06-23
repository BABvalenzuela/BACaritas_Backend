using System;
using System.Collections.Generic;
using System.Text;
using BACaritas.Backend.Application.Features.Interfaces.Campania;
using BACaritas.Backend.Application.Features.Interfaces.Home;
using BACaritas.Backend.Infrastructure.Queries;
using BACaritas.Backend.Infrastructure.Queries.Home;
using BACaritas.Backend.Infrastructure.Repositories.Home;
using BACaritas.Backend.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace BACaritas.Backend.Infrastructure;

public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IHomeRepositories, HomeRepositores>();
        services.AddScoped<IHomeQueries, HomeQueries>();

        services.AddScoped<ICampaniaQueries, CampaniaQueries>();
        return services;
    }
}


