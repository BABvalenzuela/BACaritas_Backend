using System;
using System.Collections.Generic;
using System.Text;

namespace BACaritas.Backend.Application.Models;


public class ResponseData<T>
{
	public bool Exitoso { get; set; }
	public string Descripcion { get; set; }
	public T Resultado { get; set; }
	public object Errores { get; set; }
	private int Code { get; set; }
	public void SetCode(int code) => Code = code;
	public int GetCode() => Code;
}
