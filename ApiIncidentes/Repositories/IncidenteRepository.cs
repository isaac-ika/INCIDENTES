namespace ApiIncidentes.Repositories
{
    using System.Data;
    using System.Text.Json;
    using System.Text.Json.Serialization;
    using Dapper;
    using ApiIncidentes.Infrastructure;
    using ApiIncidentes.Models.Dtos;
    using ApiIncidentes.Repositories.Interfaces;

    public class IncidenteRepository : IIncidenteRepository
    {
        private readonly IMySqlConnectionFactory _factory;
        public IncidenteRepository(IMySqlConnectionFactory factory) => _factory = factory;

        public async Task<string> InsertarIncidenteAsync(IncidenteRequest request)
        {
            await using var con = _factory.Create();
            await con.OpenAsync();

            // 1) Serializa el payload (camelCase, sin nulls)
            var payload = JsonSerializer.Serialize(
                request,
                new JsonSerializerOptions
                {
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                }
            );

            // 2) Guardar → OUT p_id
            var pSave = new DynamicParameters();
            pSave.Add("p_payload", payload, DbType.String, ParameterDirection.Input);
            pSave.Add("p_id", dbType: DbType.Int64, direction: ParameterDirection.Output);


            //Aqui es donde debemos meter el numero SP de insert
            await con.ExecuteAsync("SP_PrimerGuardado", pSave, commandType: CommandType.StoredProcedure);
            var newId = pSave.Get<long>("p_id");

            // 3) Folio → OUT nuevo_folio (nombre exacto de tu SP)
            var pFolio = new DynamicParameters();
            pFolio.Add("nuevo_folio", dbType: DbType.String, size: 32, direction: ParameterDirection.Output);

            await con.ExecuteAsync("SP_GenerarFolio", pFolio, commandType: CommandType.StoredProcedure);
            var folio = pFolio.Get<string>("nuevo_folio");

            // 4) Actualiza la fila con el folio
            const string upd = "UPDATE incidentes SET folio=@folio WHERE id=@id;";
            await con.ExecuteAsync(upd, new { folio, id = newId });

            return folio;
        }
    }
}
