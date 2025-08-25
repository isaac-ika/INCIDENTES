// Services/CatalogosService.cs
using System.Data;
using ApiIncidentes.Infrastructure;
using ApiIncidentes.Models.Dtos;
using Dapper;

namespace ApiIncidentes.Services
{
    public class CatalogosService
    {
        private readonly IMySqlConnectionFactory _factory;
        public CatalogosService(IMySqlConnectionFactory factory) => _factory = factory;

        public Task<IEnumerable<CatalogoItem>> TipoRol() => Ejecutar("SP_TipoRol");
        public Task<IEnumerable<CatalogoItem>> TipoNacionalidad() => Ejecutar("SP_TipoNacionalidad");
        public Task<IEnumerable<CatalogoItem>> TipoGenero() => Ejecutar("SP_TipoGenero");
        public Task<IEnumerable<CatalogoItem>> TipoCalibre() => Ejecutar("SP_TipoCalibre");
        public Task<IEnumerable<CatalogoItem>> MarcaArma() => Ejecutar("SP_MarcaArma");
        public Task<IEnumerable<CatalogoItem>> ModeloArma() => Ejecutar("SP_ModeloArma");
        public Task<IEnumerable<CatalogoItem>> TipoArma() => Ejecutar("SP_TipoArma");
        public Task<IEnumerable<CatalogoItem>> SubtiposArma(int p_id_padre) => Ejecutar("SP_SubtiposArma", new { p_id_padre });
        public Task<IEnumerable<CatalogoItem>> ClaseVehiculo() => Ejecutar("SP_ClaseVehiculo");
        public Task<IEnumerable<CatalogoItem>> TipoVehiculo(int p_id_padre) => Ejecutar("SP_TipoVehiculo", new { p_id_padre });
        public Task<IEnumerable<CatalogoItem>> TipoOrigenIncidente() => Ejecutar("SP_TipoOrigenIncidente");


        public Task<IEnumerable<CatalogoItem>> TipoAutoridadResponsable() => Ejecutar("SP_AutoridadResponsable");
        public Task<IEnumerable<CatalogoItem>> TipoDependenciaRecibe() => Ejecutar("SP_TipoDependenciaRecibe");
        public Task<IEnumerable<CatalogoItem>> Motivo() => Ejecutar("SP_Motivo");
        public Task<IEnumerable<CatalogoItem>> MarcaVehiculo() => Ejecutar("SP_MarcaVehiculo");
        public Task<IEnumerable<CatalogoItem>> Estado() => Ejecutar("SP_Estado");
        public Task<IEnumerable<CatalogoItem>> Municipio(int p_id_padre) => Ejecutar("SP_Municipio", new { p_id_padre });
        public Task<IEnumerable<CatalogoItem>> SubMotivo(int p_id_padre) => Ejecutar("SP_SubMotivo", new { p_id_padre });
        public Task<IEnumerable<CatalogoItem>> SubMarca(int p_id_padre) => Ejecutar("SP_SubMarca", new { p_id_padre });




        private async Task<IEnumerable<CatalogoItem>> Ejecutar(string sp, object? parametros = null)
        {
            using var conn = _factory.Create();
            var filas = await conn.QueryAsync(sp, parametros, commandType: CommandType.StoredProcedure);

            var lista = new List<CatalogoItem>();
            foreach (var fila in filas)
            {
                var dict = (IDictionary<string, object>)fila;

                int id = GetInt(dict, "ID", "Id");
                string nombre = GetStr(dict,
                    "Tipo_origen", "Tipo_genero", "Tipo_rol", "Tipo_nacionalidad",
                    "Tipo_calibre", "Marca", "modelo", "Tipo_arma", "Subtipo_arma",
                    "Clase", "Tipo_vehiculo", "Nombre", "Descripcion", "clase_vehiculo",
                    "Tipo_autoridad", "Descripcion", "Descripcion_motivo", "marca",
                    "Estado");

                int? padre = GetNullableInt(dict, "FK_Padre", "FK_padre", "PadreId");
                bool? activo = GetNullableBool(dict, "Activo");

                lista.Add(new CatalogoItem { Id = id, Nombre = nombre, PadreId = padre, Activo = activo });
            }
            return lista;
        }

        private static string GetStr(IDictionary<string, object> d, params string[] keys)
        {
            foreach (var k in keys)
            {
                var key = d.Keys.FirstOrDefault(x => string.Equals(x, k, StringComparison.OrdinalIgnoreCase));
                if (key != null && d[key] is not null && d[key] != DBNull.Value)
                    return Convert.ToString(d[key]) ?? "";
            }
            return "";
        }
        private static int GetInt(IDictionary<string, object> d, params string[] keys)
            => (int)(GetNullableInt(d, keys) ?? 0);

        private static int? GetNullableInt(IDictionary<string, object> d, params string[] keys)
        {
            foreach (var k in keys)
            {
                var key = d.Keys.FirstOrDefault(x => string.Equals(x, k, StringComparison.OrdinalIgnoreCase));
                if (key != null && d[key] is not null && d[key] != DBNull.Value)
                    return Convert.ToInt32(d[key]);
            }
            return null;
        }
        private static bool? GetNullableBool(IDictionary<string, object> d, params string[] keys)
        {
            foreach (var k in keys)
            {
                var key = d.Keys.FirstOrDefault(x => string.Equals(x, k, StringComparison.OrdinalIgnoreCase));
                if (key != null && d[key] is not null && d[key] != DBNull.Value)
                {
                    var v = d[key];
                    if (v is bool b) return b;
                    if (v is sbyte sb) return sb != 0;          
                    if (v is byte by) return by != 0;
                    return Convert.ToInt32(v) != 0;
                }
            }
            return null;
        }


        public async Task<IEnumerable<dynamic>> ConsultarIncidenteAsync(
    string? folio = null,
    DateTime? fechaInicio = null,
    DateTime? fechaFinal = null,
    int? idMotivo = null,
    string? estado = null)
        {
            using var conn = _factory.Create();
            var parametros = new DynamicParameters();
            parametros.Add("p_folio", folio, DbType.String);
            parametros.Add("p_fecha_inicio", fechaInicio, DbType.Date);
            parametros.Add("p_fecha_final", fechaFinal, DbType.Date);
            parametros.Add("p_id_motivo", idMotivo, DbType.Int32);
            parametros.Add("p_estado", estado, DbType.String);

            
            using var multi = await conn.QueryMultipleAsync(
                "sp_ConsultarIncidente", parametros, commandType: CommandType.StoredProcedure);

            var datos = await multi.ReadAsync();       
            var ubicacion = await multi.ReadAsync();  
            var personas = await multi.ReadAsync();     
            var vehiculos = await multi.ReadAsync();   
            var armas = await multi.ReadAsync();        

            return new[] { new {
        Datos = datos.ToList(),
        Ubicacion = ubicacion.ToList(),
        Personas = personas.ToList(),
        Vehiculos = vehiculos.ToList(),
        Armas = armas.ToList()
    }};
        }
    }
}
