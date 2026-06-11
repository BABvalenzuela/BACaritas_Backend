using BACaritas.Backend.Application.Features.Interfaces.Home;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BACaritas.Backend.API.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class HomeController : ControllerBase
	{
		private readonly IHomeQueries _homeQueries;
		private readonly IHomeRepositories _homeRepositories;

		public HomeController(IHomeQueries homeQueries, IHomeRepositories homeRepositories)
		{
			_homeQueries = homeQueries;
			_homeRepositories = homeRepositories;
		}


		[HttpGet("HealtCheck")]
		public async Task<ActionResult<string>> HealtCheck()
		{
			try
			{
				return Ok("I'm alive");
			}
			catch (Exception ex)
			{
				return BadRequest(ex.Message);
			}
		}

		[HttpGet("Ejemplo")]
		public async Task<List<string>> Ejemplo()
		{
			var queryResult = await _homeQueries.HomeQuery();

			var repositoryResult = await _homeRepositories.HomeRepository();

			var resultado = new List<string>();
			resultado.AddRange(queryResult);
			resultado.AddRange(repositoryResult);

			return resultado;
		}

		[HttpGet("EjemploPost")]
		public async Task<ActionResult<string>> EjemploPost()
		{
			try
			{
				return Ok("I'm alive");
			}
			catch (Exception ex)
			{
				return BadRequest(ex.Message);
			}
		}
	}
}