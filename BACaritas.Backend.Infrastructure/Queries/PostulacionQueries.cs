using BACaritas.Backend.Application.Features.Interfaces.Postulacion;
using BACaritas.Backend.Application.Models.Responses;
using System;
using System.Collections.Generic;
using System.Text;

namespace BACaritas.Backend.Infrastructure.Queries
{
    public class PostulacionQueries : IPostulacionQueries
    {
        public async Task<List<PostulacionPanelResponse>> GetPanelPostulaciones()
        {
            var result = new List<PostulacionPanelResponse>();

            string[] nombres = { "Juanita Maria Perez", "María Lorca", "Carlos Muñoz", "Ana Silva", "Luis Fuentealba", "Elena Castro", "Pedro Morales", "Lucía Díaz", "Diego Soto", "Sonia Tapia" };
            string[] ruts = { "15.234.567-8", "18.432.119-K", "12.987.654-3", "20.112.345-6", "9.876.543-2", "16.778.990-1", "14.556.778-9", "19.887.665-4", "22.334.445-5", "11.223.334-5" };
            string[] estados = { "En proceso", "Aceptado", "En proceso", "Rechazado", "En proceso", "Aceptado", "En proceso", "En proceso", "Aceptado", "Rechazado" };

            for (int i = 0; i < 10; i++)
            {
                result.Add(new PostulacionPanelResponse
                {
                    IdPostulacion = i + 1,
                    NombreBeneficiario = nombres[i],
                    RutBeneficiario = ruts[i],
                    EstadoPostulacion = estados[i],
                    FechaCreacion = DateTime.Now.AddDays(-i)
                });
            }

            return await Task.FromResult(result);
        }

        public async Task<PostulacionDetalleResponse?> GetDetallePostulacion(int idPostulacion)
        {
            var result = new PostulacionDetalleResponse
            {
                IdFamilia = idPostulacion,
                Direccion = "Av. El Tránsito 1420",
                NombreEstado = "En proceso",
                FechaPostulacion = DateTime.Now.AddDays(-5),
                NombreJefeHogar = "Juanita Maria Perez Lopez",
                CantidadIntegrantes = 2,
                
                Documentos = new List<DocumentoAdjuntoDto>
                {
                    new DocumentoAdjuntoDto 
                    { 
                        NombreArchivo = "Registro social de Hogares.pdf", 
                        TamanoArchivo = "2 MB", 
                        FechaSubida = "Jan 4, 2026" 
                    }
                },
                
                CajaAsignada = new CajaAsignadaDto
                {
                    IdCaja = 102,
                    NombreCaja = "Caja navideña para 6 personas",
                    DetalleMercaderia = new List<string>
                    {
                        "5 latas de Atún",
                        "2kg de arroz",
                        "2kg de fideos",
                        "2kg de legumbres",
                        "2 cajas de puré",
                        "3 botellas de aceite vegetal",
                        "1 Botella de Vino"
                    }
                }
            };

            return await Task.FromResult(result);
        }
    }
}