using System;
using System.Collections.Generic;
using System.Text;
using BACaritas.Backend.Application.Features.Interfaces.Home;

namespace BACaritas.Backend.Infrastructure.Repositories.Home;

public class HomeRepositores : IHomeRepositories
{
	public Task<List<string>> HomeRepository()
	{
		var resultado = new List<string>();
		resultado.Add("Insert 1");
		resultado.Add("Insert 2");
		resultado.Add("Insert 3");
		return Task.FromResult(resultado);
	}
}
