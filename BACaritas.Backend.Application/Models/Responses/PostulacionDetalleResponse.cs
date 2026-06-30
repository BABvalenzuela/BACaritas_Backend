using System;
using System.Collections.Generic;
using System.Text;

namespace BACaritas.Backend.Application.Models.Responses
{
    public class PostulacionDetalleResponse
    {
        public int IdFamilia { get; set; }
        public string Direccion { get; set; } = string.Empty;
        public string NombreEstado { get; set; } = string.Empty;
        public DateTime FechaPostulacion { get; set; }
        public string NombreJefeHogar { get; set; } = string.Empty;
        public int CantidadIntegrantes { get; set; }
        public List<DocumentoAdjuntoDto> Documentos { get; set; } = new();
        public CajaAsignadaDto CajaAsignada { get; set; } = new();
    }

    public class DocumentoAdjuntoDto
    {
        public string NombreArchivo { get; set; } = string.Empty;
        public string TamanoArchivo { get; set; } = string.Empty;
        public string FechaSubida { get; set; } = string.Empty;
    }

    public class CajaAsignadaDto
    {
        public int IdCaja { get; set; }
        public string NombreCaja { get; set; } = string.Empty;
        public List<string> DetalleMercaderia { get; set; } = new();
    }
}