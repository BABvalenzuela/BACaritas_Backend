using BACaritas.Backend.Application.Features.Interfaces.Home;
using BACaritas.Backend.Application.Models;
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
		public async Task<ResponseData<List<string>>> Ejemplo()
		{
			var queryResult = await _homeQueries.HomeQuery();

		//	throw new NotImplementedException();
	//		var repositoryResult = await _homeRepositories.HomeRepository();

			//var resultado = new List<string>();
			//resultado.AddRange(queryResult);
			//resultado.AddRange(repositoryResult);

			return queryResult;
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