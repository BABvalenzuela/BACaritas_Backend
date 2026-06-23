using System;
using System.Collections.Generic;
using System.Text;
using BACaritas.Backend.Application.Models.Responses;

namespace BACaritas.Backend.Application.Features.Interfaces.Campania;

public interface ICampaniaQueries
{
	Task<List<CampaniaPanelResponse>> GetCampaniaPanel(Guid idCampania);

}
