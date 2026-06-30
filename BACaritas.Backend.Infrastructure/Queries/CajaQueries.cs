using BACaritas.Backend.Application.Features.Interfaces.Caja;
using BACaritas.Backend.Application.Models;
using BACaritas.Backend.Application.Models.Responses;
using Dapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace BACaritas.Backend.Infrastructure.Queries
{
    public class CajaQueries : ICajaQueries
    {
        // En lugar de una conexión suelta, usamos la interfaz de contexto del proyecto
        private readonly IDbConnection _dbConn;
        private readonly ILogger<CajaQueries> _logger;

        // Modificamos el constructor para que Visual Studio le pase la conexión YA INICIALIZADA
        public CajaQueries(IDbConnection dbConn, ILogger<CajaQueries> logger)
        {
            _dbConn = dbConn;
            _logger = logger;

            // LÍNEA DE EMERGENCIA: Si el framework no le pasa el string de conexión, se lo inyectamos a mano aquí:
            if (string.IsNullOrEmpty(_dbConn.ConnectionString))
            {
             
                _dbConn.ConnectionString = "Host=192.168.200.8;Database=db_ba_caritas;Username=postgres;Password=Biometria123";
            }
        }

        // Tarea: Consulta de catálogo de productos usando SqlBuilder
        public async Task<ResponseData<IEnumerable<CatalogoProductoResponse>>> GetCatalogoProductos(bool? activo)
        {
            try
            {
                // Aseguramos que la conexión se abra con el String de Conexión correcto
                if (_dbConn.State == ConnectionState.Closed) _dbConn.Open();

                // 1. INYECCIÓN AUTOMÁTICA DE DATOS DESDE EL BACKEND (.CS)
                try
                {
                    // Preguntamos al servidor si ya hay productos registrados
                    string verificarSql = "SELECT COUNT(1) FROM public.producto;";
                    int cantidad = await _dbConn.ExecuteScalarAsync<int>(verificarSql);

                    // Si la cuenta da 0 (está vacía), el backend mete estos 4 productos de prueba
                    if (cantidad == 0)
                    {
                        string insertarSql = @"
                            INSERT INTO public.producto (nombre_producto, unidad_medida, stock) VALUES ('Aceite Vegetal 1L', 'Botella', 250);
                            INSERT INTO public.producto (nombre_producto, unidad_medida, stock) VALUES ('Arroz 1kg', 'Bolsa', 400);
                            INSERT INTO public.producto (nombre_producto, unidad_medida, stock) VALUES ('Harina con Polvos 1kg', 'Paquete', 180);
                            INSERT INTO public.producto (nombre_producto, unidad_medida, stock) VALUES ('Salsa de Tomate 200g', 'Caja', 300);
                        ";
                        await _dbConn.ExecuteAsync(insertarSql);
                        _logger.LogInformation("CajaQueries: ¡Se cargaron los productos iniciales con éxito!");
                    }
                }
                catch (Exception ex)
                {
                  
                    _logger.LogWarning($"Aviso en carga inicial: {ex.Message}");    
                }

                var sb = new SqlBuilder();
                var template = sb.AddTemplate(@"
                    SELECT 
                        id_producto      AS IdProducto,
                        nombre_producto  AS NombreProducto,
                        unidad_medida    AS UnidadMedida,
                        stock            AS Stock
                    FROM public.producto
                    /**where**/
                    /**orderby**/
                ");

                sb.OrderBy("nombre_producto asc");
              var resultado = await _dbConn.QueryAsync<CatalogoProductoResponse>(template.RawSql, template.Parameters);
                _dbConn.Close();

                if (resultado != null && resultado.Any())
                {
                    return new ResponseData<IEnumerable<CatalogoProductoResponse>> { Descripcion = "Ok", Resultado = resultado, Exitoso = true };
                }
                else
                {
                    return new ResponseData<IEnumerable<CatalogoProductoResponse>> { Descripcion = "No hay registros asociados", Resultado = Enumerable.Empty<CatalogoProductoResponse>(), Exitoso = false };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "GetCatalogoProductos: Error inesperado");
                if (_dbConn.State == ConnectionState.Open) _dbConn.Close();
                return new ResponseData<IEnumerable<CatalogoProductoResponse>> { Descripcion = $"Error: {ex.Message}", Resultado = null, Exitoso = false };
            }
        }

        // Tarea: Crear caja navideña resguardando la integridad en las tablas relacionales
        public async Task<ResponseData<bool>> CrearCajaNavidena(CajaCreateRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.NombreCaja) || request.Productos == null || !request.Productos.Any())
                {
                    _logger.LogWarning("CrearCajaNavidena: Parámetros inválidos enviados.");
                    return new ResponseData<bool> { Descripcion = "Faltan parámetros obligatorios", Resultado = false, Exitoso = false };
                }

                _dbConn.Open();
                // Usamos Transacción para cumplir con el criterio de "No crear cajas sin productos válidos"
                using var transaction = _dbConn.BeginTransaction();

                try
                {
                    // 1. Validar que cada producto enviado exista realmente en el catálogo
                    foreach (var item in request.Productos)
                    {
                        string verifySql = "SELECT COUNT(1) FROM public.producto WHERE id_producto = @IdProducto;";
                        int existe = await _dbConn.ExecuteScalarAsync<int>(verifySql, new { IdProducto = item.IdProducto }, transaction);

                        if (existe == 0)
                        {
                            _logger.LogWarning($"CrearCajaNavidena: El producto ID {item.IdProducto} no existe.");
                            transaction.Rollback();
                            _dbConn.Close();
                            return new ResponseData<bool> { Descripcion = $"El producto con ID {item.IdProducto} no existe en el catálogo", Resultado = false, Exitoso = false };
                        }
                    }

                    // 2. Insertar la Caja principal
                    string insertCajaSql = @"
                        INSERT INTO public.caja (nombre_caja, imagen_url) 
                        VALUES (@NombreCaja, @ImagenCaja) 
                        RETURNING id_caja;";

                    int nuevoIdCaja = await _dbConn.ExecuteScalarAsync<int>(insertCajaSql, new
                    {
                        NombreCaja = request.NombreCaja,
                        ImagenCaja = request.ImagenCaja
                    }, transaction);

                    // 3. Insertar los enlaces en la tabla intermedia caja_producto
                    string insertRelacionSql = @"
                        INSERT INTO public.caja_producto (id_caja, id_producto, cantidad) 
                        VALUES (@IdCaja, @IdProducto, @Cantidad);";

                    foreach (var item in request.Productos)
                    {
                        await _dbConn.ExecuteAsync(insertRelacionSql, new
                        {
                            IdCaja = nuevoIdCaja,
                            IdProducto = item.IdProducto,
                            Cantidad = item.Cantidad
                        }, transaction);
                    }

                    transaction.Commit();
                    _dbConn.Close();

                    _logger.LogInformation($"CrearCajaNavidena: Caja registrada exitosamente con el ID {nuevoIdCaja}.");
                    return new ResponseData<bool> { Descripcion = "Ok", Resultado = true, Exitoso = true };
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CrearCajaNavidena: Error general en infraestructura");
                if (_dbConn.State == ConnectionState.Open) _dbConn.Close();
                return new ResponseData<bool> { Descripcion = "Error interno en el servidor al guardar la caja", Resultado = false, Exitoso = false };
            }
        }
    }
}