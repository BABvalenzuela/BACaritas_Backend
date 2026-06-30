using BACaritas.Backend.Application.Features.Interfaces.Campania;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BACaritas.Backend.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CampaniaController : ControllerBase
    {
        private readonly ICampaniaQueries _campaniaQueries;

        public CampaniaController(ICampaniaQueries campaniaQueries)
		{
			_campaniaQueries = campaniaQueries;
		}

        [HttpGet("GetCampaniaPanel")]
        public async Task<IActionResult> GetCampaniaPanel(Guid idCampania)
		{
			var campaniaPanel = await _campaniaQueries.GetCampaniaPanel(idCampania);
			return Ok(campaniaPanel);
		}
	}
}
