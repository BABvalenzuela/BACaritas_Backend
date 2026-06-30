using System.Collections.Generic;
using System.Threading.Tasks;
using BACaritas.Backend.Application.Models;
using BACaritas.Backend.Application.Models.Responses;

namespace BACaritas.Backend.Application.Features.Interfaces.Caja
{
    public interface ICajaQueries
    {
        Task<ResponseData<IEnumerable<CatalogoProductoResponse>>> GetCatalogoProductos(bool? activo);
        Task<ResponseData<bool>> CrearCajaNavidena(CajaCreateRequest request);
    }
}