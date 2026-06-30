using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using BACaritas.Backend.Application.Models;
using BACaritas.Backend.Application.Features.Interfaces.Caja;
using BACaritas.Backend.Application.Models.Responses;

namespace BACaritas.Backend.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CajaController : ControllerBase
    {
        private readonly ICajaQueries _cajaQueries;

        public CajaController(ICajaQueries cajaQueries)
        {
            _cajaQueries = cajaQueries;
        }

        [HttpGet("GetCatalogoProductos")]
        public async Task<IActionResult> GetCatalogoProductos([FromQuery] bool? activo)
        {
            // Forzamos la lectura explícita del tipo ResponseData para que no lo tome como un object plano
            ResponseData<IEnumerable<CatalogoProductoResponse>> response = await _cajaQueries.GetCatalogoProductos(activo);

            if (response.Exitoso == false) return BadRequest(response);
            return Ok(response);
        }

        [HttpPost("CrearCajaNavidena")]
        public async Task<IActionResult> CrearCajaNavidena([FromBody] CajaCreateRequest request)
        {
            // Forzamos la lectura explícita del tipo ResponseData<bool>
            ResponseData<bool> response = await _cajaQueries.CrearCajaNavidena(request);

            if (response.Exitoso == false) return BadRequest(response);
            return Ok(response);
        }
    }
}