using System;
using System.Collections.Generic;
using System.Text;
using BACaritas.Backend.Application.Features.Interfaces.Home;
using BACaritas.Backend.Application.Models;

namespace BACaritas.Backend.Infrastructure.Queries.Home;

public class HomeQueries : IHomeQueries
{
    public async Task<ResponseData<List<string>>> HomeQuery()
    {
        var resultado = new List<string>();
        resultado.Add("Resultado 1");
		resultado.Add("Resultado 2");
        resultado.Add("Resultado 3");
        return new ResponseData<List<string>>()
		{
			Exitoso = true,
			Descripcion = "Consulta exitosa",
			Resultado = resultado
		};

	}
}
