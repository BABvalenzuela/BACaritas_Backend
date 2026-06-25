using System;
using System.Collections.Generic;
using System.Text;
using BACaritas.Backend.Application.Features.Interfaces.Home;
using BACaritas.Backend.Application.Models;
using BACaritas.Backend.Domain.Entities;

namespace BACaritas.Backend.Infrastructure.Repositories.Home;

public class HomeRepositores : IHomeRepositories
{
	private readonly CaritasDbContext _context;

	public HomeRepositores(CaritasDbContext context)
	{

		_context = context;
	}

	public async Task<ResponseData<bool>> DemoMediador(bool activo)
	{
		try
		{
			var nuevaEntidad = new HomeDto()
			{
				Descripcion = $"nuevo registro creado {DateTime.Now}"

			};

			_context.Homes.Add(nuevaEntidad);
			await _context.SaveChangesAsync();
			return new ResponseData<bool>()
			{
				Descripcion = activo ? "Activo Verdadero" : "Activo Falso",
				Resultado = activo,


			};
		}

		catch (Exception ex)
		{

			return new ResponseData<bool>()
			{

				Descripcion = "Transaccion Fallida",
				Resultado = false,
				Exitoso = false

			};
		}
	}

    public Task<ResponseData<List<string>>> PostHome()
    {
        throw new NotImplementedException();
    }
}
