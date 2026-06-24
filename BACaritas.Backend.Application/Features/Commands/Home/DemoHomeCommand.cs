using System;
using System.Collections.Generic;
using System.Text;
using BACaritas.Backend.Application.Models;
using MediatR;

namespace BACaritas.Backend.Application.Features.Commands.Home;

public class DemoHomeCommand : IRequest<ResponseData<bool>>
{

    public bool Activo { get; set; }

    public DemoHomeCommand(bool activo)
    {
        Activo = activo;
    }
}