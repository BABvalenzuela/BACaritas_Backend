using System;
using System.Collections.Generic;
using System.Text;

namespace BACaritas.Backend.Application.Models.Responses
{
    public class PostulacionPanelResponse
    {
        public int IdPostulacion { get; set; }
        public string NombreBeneficiario { get; set; } = string.Empty;
        public string RutBeneficiario { get; set; } = string.Empty;
        public string EstadoPostulacion { get; set; } = string.Empty;
        public DateTime FechaCreacion { get; set; }
    }
}
