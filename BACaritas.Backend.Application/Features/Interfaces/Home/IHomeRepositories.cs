using System;
using System.Collections.Generic;
using System.Text;
using BACaritas.Backend.Application.Models;

namespace BACaritas.Backend.Application.Features.Interfaces.Home;

public interface IHomeRepositories
{
	Task<ResponseData<List<string>>> PostHome();

    Task<ResponseData<bool>> DemoMediador(bool activo);

}
