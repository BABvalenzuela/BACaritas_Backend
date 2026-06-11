using System;
using System.Collections.Generic;
using System.Text;
using BACaritas.Backend.Application.Features.Interfaces.Home;

namespace BACaritas.Backend.Infrastructure.Queries.Home;

public class HomeQueries : IHomeQueries
{
    public async Task<List<string>> HomeQuery()
    {
        var resultado = new List<string>();
        resultado.Add("Resultado 1");
		resultado.Add("Resultado 2");
        resultado.Add("Resultado 3");
        return resultado;

	}
}
