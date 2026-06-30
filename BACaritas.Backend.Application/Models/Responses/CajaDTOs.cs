using System;
using System.Collections.Generic;
using System.Text;

namespace BACaritas.Backend.Application.Models.Responses
{
    // 1. Molde para mostrar los productos del catálogo en la web
    public class CatalogoProductoResponse
    {
        public int IdProducto { get; set; }
        public string NombreProducto { get; set; } = string.Empty;
        public string UnidadMedida { get; set; } = string.Empty;
        public int Stock { get; set; }
    }

    // 2. Molde para recibir los datos de una nueva caja navideña desde el formulario
    public class CajaCreateRequest
    {
        public string NombreCaja { get; set; } = string.Empty;
        public string ImagenCaja { get; set; } = string.Empty;
        public List<ItemProductoRequest> Productos { get; set; } = new List<ItemProductoRequest>();
    }

    // 3. Molde para el detalle de cada producto dentro de la caja
    public class ItemProductoRequest
    {
        public int IdProducto { get; set; }
        public int Cantidad { get; set; }
    }
}