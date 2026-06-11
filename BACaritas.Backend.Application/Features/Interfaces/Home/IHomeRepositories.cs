using System;
using System.Collections.Generic;
using System.Text;

namespace BACaritas.Backend.Application.Features.Interfaces.Home;

public interface IHomeRepositories
{
	Task<List<string>> HomeRepository();

}
