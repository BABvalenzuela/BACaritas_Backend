using System.Net;
using System.Text.Json;
using BACaritas.Backend.Application.Models;

namespace BACaritas.Backend.API.Middlewares;

public class HttpGlobalExceptionMiddleware
{
	private readonly RequestDelegate _next;
	private readonly ILogger<HttpGlobalExceptionMiddleware> _logger;

	public HttpGlobalExceptionMiddleware(RequestDelegate next, ILogger<HttpGlobalExceptionMiddleware> logger)
	{
		_next = next;
		_logger = logger;
	}

	public async Task Invoke(HttpContext context)
	{
		try
		{
			await _next(context);
		}
		catch (Exception error)
		{
			_logger.LogError(new EventId(error.HResult),
				error,
				error.Message);

			var response = context.Response;
			response.ContentType = "application/json";
			string message;
			object errors = null;
			object data = null;
			bool success = false;

			switch (error)
			{
				case ApiException e:
					response.StatusCode = (int)e.Code;
					message = e.MessageApi;
					errors = e.Errors;
					data = e.Result;
					success = e.Success;
					break;
				default:
					response.StatusCode = (int)HttpStatusCode.InternalServerError;
					message = "Ha ocurrido un error, por favor comuníquese con el administrador del sistema," + error.Message + " " + error.InnerException + " " + error.Source;
					break;
			}

			var result = JsonSerializer.Serialize(new ResponseData<object> { Exitoso = success, Descripcion = message, Resultado = data, Errores = errors });
			await response.WriteAsync(result);
		}
	}
}
