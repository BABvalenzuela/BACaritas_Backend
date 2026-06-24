using System;
using System.Collections.Generic;
using System.Text;
using BACaritas.Backend.Application.Features.Interfaces.Home;
using BACaritas.Backend.Application.Models;
using MediatR;

namespace BACaritas.Backend.Application.Features.Commands.Home;

public class DemoHomeCommandHandler : IRequestHandler<DemoHomeCommand, ResponseData<bool>>
{
    private readonly IHomeRepositories _repository;

    public DemoHomeCommandHandler(IHomeRepositories repository)
    {
        _repository = repository;
    }

    public async Task<ResponseData<bool>> Handle(DemoHomeCommand command, CancellationToken cancellationToken)
    {
        
        var result = await _repository.DemoMediador(command.Activo);
        return result;
    }

}