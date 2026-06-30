using BACaritas.Backend.Application.Features.Interfaces.Caja;
using BACaritas.Backend.Application.Features.Interfaces.Campania;
using BACaritas.Backend.Application.Features.Interfaces.Home;
using BACaritas.Backend.Application.Features.Interfaces.Postulacion;
using BACaritas.Backend.Infrastructure.Queries;
using BACaritas.Backend.Infrastructure.Queries.Home;
using BACaritas.Backend.Infrastructure.Repositories;
using BACaritas.Backend.Infrastructure.Repositories.Home;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace BACaritas.Backend.Infrastructure;

public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
    
	
		string sc = configuration.GetSection("connectionStrings")["Caritasdb"] ?? "";
		services.AddDbContext<CaritasDbContext>(options =>options.UseNpgsql(sc));

        services.AddScoped<IHomeRepositories, HomeRepositores>();
		services.AddScoped<IHomeQueries, HomeQueries>();
        services.AddScoped<IPostulacionQueries, PostulacionQueries>();
        services.AddScoped<ICampaniaQueries, CampaniaQueries>();
        services.AddScoped<ICajaQueries, CajaQueries>();
        services.AddScoped<IDbConnection>(sp => new NpgsqlConnection(configuration.GetConnectionString("DefaultConnection")));
        return services;
    }
}


