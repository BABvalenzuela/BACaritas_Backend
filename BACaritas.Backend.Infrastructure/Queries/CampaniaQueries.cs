using System;
using System.Collections.Generic;
using System.Text;
using BACaritas.Backend.Application.Features.Interfaces.Campania;
using BACaritas.Backend.Application.Models.Responses;

namespace BACaritas.Backend.Infrastructure.Queries;

public class CampaniaQueries: ICampaniaQueries
{
	public async Task<List<Application.Models.Responses.CampaniaPanelResponse>> GetCampaniaPanel(Guid idUsuario)
	{
		var campanias = new List<CampaniaPanelResponse>
		{
			new CampaniaPanelResponse
			{
				IdCampania = 1,
				NombreCampania = "Campaña 1"
			}
		};
		return campanias;

	}
}
