using BACaritas.Backend.Application.Features.Interfaces.Postulacion;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BACaritas.Backend.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostulacionController : ControllerBase
    {
        private readonly IPostulacionQueries _postulacionQueries;

        // Inyección oficial por constructor según las pautas de la asignatura
        public PostulacionController(IPostulacionQueries postulacionQueries)
        {
            _postulacionQueries = postulacionQueries;
        }

        // Endpoint 1: Resumen/Listado para el Panel con los 10 elementos
        [HttpGet("GetPanelPostulaciones")]
        public async Task<IActionResult> GetPanelPostulaciones()
        {
            var resultado = await _postulacionQueries.GetPanelPostulaciones();
            return Ok(resultado);
        }

        // Endpoint 2: Detalle General por ID
        [HttpGet("GetDetallePostulacion/{idPostulacion}")]
        public async Task<IActionResult> GetDetallePostulacion(int idPostulacion)
        {
            var resultado = await _postulacionQueries.GetDetallePostulacion(idPostulacion);
            if (resultado == null)
            {
                return NotFound("No se encontró la postulación solicitada.");
            }
            return Ok(resultado);
        }
    }
}