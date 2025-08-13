namespace ApiIncidentes.Repositories
{
    using ApiIncidentes.Infrastructure;
    using ApiIncidentes.Models.Dtos;
    using ApiIncidentes.Repositories.Interfaces;
    using Dapper;
    using System.Data;
    using System.Globalization;
    using System.Text.Json;
    using System.Text.Json.Serialization;

    public class IncidenteRepository : IIncidenteRepository
    {
        private readonly IMySqlConnectionFactory _factory;
        public IncidenteRepository(IMySqlConnectionFactory factory) => _factory = factory;

        public async Task<string> InsertarIncidenteAsync(IncidenteRequest request)
        {
            string folio = null;
            //await using var con = _factory.Create();
            //await con.OpenAsync();

            //// 1) Serializa el payload (camelCase, sin nulls)
            //var payload = JsonSerializer.Serialize(
            //    request,
            //    new JsonSerializerOptions
            //    {
            //        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            //        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            //    }
            //);

            //// 2) Guardar → OUT p_id
            //var pSave = new DynamicParameters();
            //pSave.Add("p_payload", payload, DbType.String, ParameterDirection.Input);
            //pSave.Add("p_id", dbType: DbType.Int64, direction: ParameterDirection.Output);


            ////Aqui es donde debemos meter el numero SP de insert
            //await con.ExecuteAsync("SP_InsertarIncidente", pSave, commandType: CommandType.StoredProcedure);
            //var newId = pSave.Get<long>("p_id");

            //// 3) Folio → OUT nuevo_folio (nombre exacto de tu SP)
            //var pFolio = new DynamicParameters();
            //pFolio.Add("nuevo_folio", dbType: DbType.String, size: 32, direction: ParameterDirection.Output);

            //await con.ExecuteAsync("SP_GenerarFolio", pFolio, commandType: CommandType.StoredProcedure);
            //var folio = pFolio.Get<string>("nuevo_folio");

            //// 4) Actualiza la fila con el folio
            //const string upd = "UPDATE incidentes SET folio=@folio WHERE id=@id;";
            //await con.ExecuteAsync(upd, new { folio, id = newId });

            try
            {
                await using var con = _factory.Create();
                await con.OpenAsync();

                var p = new DynamicParameters();

                // datosGenerales
                p.Add("p_fechaCaptura", request.DatosGenerales.FechaCaptura, DbType.Date);
                p.Add("p_horaCaptura", request.DatosGenerales.HoraCaptura, DbType.String);
                p.Add("p_fechaIncidente", request.DatosGenerales.FechaIncidente, DbType.Date);
                p.Add("p_horaIncidente", request.DatosGenerales.HoraIncidente, DbType.String);
                p.Add("p_tipoIncidente", request.DatosGenerales.TipoIncidente, DbType.String);
                p.Add("p_autoridadResp", request.DatosGenerales.AutoridadResp, DbType.Int32);
                p.Add("p_origenIncidente", request.DatosGenerales.OrigenIncidente, DbType.Int32);
                p.Add("p_referenciaOrigen", request.DatosGenerales.ReferenciaOrigen, DbType.String);
                p.Add("p_agenciaRecibe", request.DatosGenerales.AgenciaRecibe, DbType.String);
                p.Add("p_dependencia", request.DatosGenerales.Dependencia, DbType.Int32);

                var idMotivo = request.Motivos?.FirstOrDefault()?.id_subcategoria;
                p.Add("p_idMotivo", idMotivo, DbType.Int32);
                // motivo
                //p.Add("p_idMotivo", request.Motivos.id_subcategoria, DbType.Int32);

                // ubicación
                p.Add("p_estado", request.Ubicacion.Estado, DbType.String);
                p.Add("p_municipio", request.Ubicacion.Municipio, DbType.String);
                p.Add("p_localidad", request.Ubicacion.Localidad, DbType.String);
                p.Add("p_colonia", request.Ubicacion.Colonia, DbType.String);
                p.Add("p_calle", request.Ubicacion.Calle, DbType.String);
                p.Add("p_noExt", request.Ubicacion.NoExt, DbType.String);
                p.Add("p_noInt", request.Ubicacion.NoInt, DbType.String);

                int? cp = null;
                if (!string.IsNullOrWhiteSpace(request.Ubicacion.CP) &&
                    int.TryParse(request.Ubicacion.CP, NumberStyles.None, CultureInfo.InvariantCulture, out var cpVal))
                {
                    cp = cpVal;
                }

                p.Add("p_CP", (object?)cp ?? DBNull.Value, DbType.Int32);
                //p.Add("p_CP", request.Ubicacion.CP, DbType.Int32);

                p.Add("p_referencias", request.Ubicacion.Referencias, DbType.String);
                p.Add("p_tipoUbicacion", request.Ubicacion.TipoUbicacion, DbType.String);

                p.Add("p_entre_calle", request.Ubicacion.EntreCalle, DbType.String);
                p.Add("p_y_entre_calle", request.Ubicacion.YCalle, DbType.String);
                p.Add("p_tramo", request.Ubicacion.Tramo, DbType.String);

                int? km = null;
                if (!string.IsNullOrWhiteSpace(request.Ubicacion?.Kilometro) &&
                    int.TryParse(request.Ubicacion.Kilometro, out var kmVal))
                    km = kmVal;

                p.Add("p_kilometro", (object?)km ?? DBNull.Value, DbType.Int32);
                //p.Add("p_kilometro", request.Ubicacion.Kilometro, DbType.String);

                p.Add("p_latitud", request.Ubicacion.Latitud, DbType.Decimal);
                p.Add("p_longitud", request.Ubicacion.LongitudCoord, DbType.Decimal);

                // descripción
                p.Add("p_descripcionHechos",
                    request.DescripcionHechos?.DescripcionHechos ?? (object)DBNull.Value,
                    DbType.String);

                //p.Add("p_descripcionHechos", request.DescripcionHechos, DbType.String);

                // usuario que captura
                p.Add("p_idUsuario", 1, DbType.Int32);

                // Parámetro OUT
                p.Add("p_id", dbType: DbType.Int32, direction: ParameterDirection.Output);

                
                

                p.Add("nuevo_folio", dbType: DbType.String, direction: ParameterDirection.Output, size: 20);
                await con.ExecuteAsync("SP_GenerarFolio", p, commandType: CommandType.StoredProcedure);
                folio = p.Get<string>("nuevo_folio"); // <-- aquí viene "20250812-5"
            }
            catch (Exception e)
            {
                folio = e.Message;
            }
            

            return folio;
        }
    }
}
