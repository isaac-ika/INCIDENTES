using ApiIncidentes.Infrastructure;
using ApiIncidentes.Models;
using ApiIncidentes.Models.Dtos;
using ApiIncidentes.Repositories.Interfaces;
using ApiIncidentes.Utils;
using Dapper;
using System;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace ApiIncidentes.Repositories
{
    public class IncidenteRepository : IIncidenteRepository
    {
        private readonly IMySqlConnectionFactory _factory;

        public IncidenteRepository(IMySqlConnectionFactory factory) => _factory = factory;

        public async Task<IncidenteResult> InsertarIncidenteAsync(IncidenteRequest request)
        {
            try
            {
                await using var con = _factory.Create();
                await con.OpenAsync();

                TrimHelper.LimpiarEspacios(request);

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
                p.Add("p_latitud", request.Ubicacion.Latitud, DbType.Decimal);
                p.Add("p_longitud", request.Ubicacion.LongitudCoord, DbType.Decimal);
                p.Add("p_descripcionHechos",
                    request.DescripcionHechos?.DescripcionHechos ?? (object)DBNull.Value,
                    DbType.String);

                p.Add("p_idUsuario", 1, DbType.Int32);





                var result = await con.QueryFirstOrDefaultAsync<dynamic>(
                "SP_InsertarIncidente", p, commandType: CommandType.StoredProcedure);

                int idIncidente = 0;
                string folioDb = string.Empty;

                if (result != null)
                {
                    var dict = (System.Collections.Generic.IDictionary<string, object>)result;

                    if (dict.TryGetValue("IdIncidente", out var idVal) && idVal != null)
                        idIncidente = Convert.ToInt32(idVal);

                    if (dict.TryGetValue("FolioGenerado", out var fVal) && fVal != null)
                        folioDb = fVal.ToString();
                }

                var response = new IncidenteResult
                {
                    Exito = idIncidente != 0,
                    ID_Incidente = idIncidente,
                    Folio = folioDb,
                    Mensaje = idIncidente != 0 ? "Guardado con éxito" : "No se obtuvo Id/Folio desde el SP"
                };

                return response;

            }
            catch (Exception e)
            {
                return new IncidenteResult
                {
                    Exito = false,
                    ID_Incidente = 0,
                    Folio = string.Empty,
                    Mensaje = e.Message
                };
            }
        }


        public async Task<bool> ActualizarIncidenteAsync(System.Text.Json.JsonElement request)
        {
            await using var con = _factory.Create();
            await con.OpenAsync();

            var parametros = new DynamicParameters();
            var json = request.GetRawText(); // Obtiene el JSON puro, tal cual lo recibes

            parametros.Add("p_json", json, DbType.String);

            await con.ExecuteAsync("SP_ActualizarIncidente_JSON", parametros, commandType: CommandType.StoredProcedure);
            return true;
        }

    }

}
