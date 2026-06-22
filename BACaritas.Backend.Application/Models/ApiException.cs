using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace BACaritas.Backend.Application.Models;


public class ApiException : Exception
{
	public HttpStatusCode Code;
	public object Errors { get; }
	public object Result { get; }
	public string MessageApi { get; }
	public bool Success { get; }

	public ApiException(
		HttpStatusCode code,
		object errors = null,
		object result = null,
		string messageApi = "!Ha ocurrido un error¡",
		bool success = false
		)
	{
		Code = code;
		Result = result;
		Errors = errors;
		MessageApi = messageApi;
		Success = success;
	}
}
