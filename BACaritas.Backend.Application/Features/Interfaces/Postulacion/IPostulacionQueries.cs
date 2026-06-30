using System.Collections.Generic;
using System.Threading.Tasks;
using BACaritas.Backend.Application.Models.Responses;

namespace BACaritas.Backend.Application.Features.Interfaces.Postulacion
{
    public interface IPostulacionQueries
    {
        Task<List<PostulacionPanelResponse>> GetPanelPostulaciones();
        Task<PostulacionDetalleResponse?> GetDetallePostulacion(int idPostulacion);
    }
}