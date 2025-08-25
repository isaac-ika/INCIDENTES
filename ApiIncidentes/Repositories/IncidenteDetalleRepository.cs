namespace ApiIncidentes.Repositories
{
    using ApiIncidentes.Infrastructure;
    using ApiIncidentes.Models.Dtos;
    using ApiIncidentes.Repositories.Interfaces;
    using Dapper;
    using System.Data;
    using System.Globalization;

    public class IncidenteDetalleRepository
    {
        private readonly IMySqlConnectionFactory _factory;
        public IncidenteDetalleRepository(IMySqlConnectionFactory factory) => _factory = factory;

        public async Task GuardarDetallesAsync(long idIncidente, PerVehArm request)
        {
            await using var con = _factory.Create();
            await con.OpenAsync();

            using var trans = con.BeginTransaction();

            try
            {

                // PERSONAS
                if (request.Personas != null)
                {
                    foreach (var p in request.Personas)
                    {
                        var param = new DynamicParameters();
                        param.Add("p_id_incidente", idIncidente, DbType.Int64);
                        param.Add("p_condicion", p.condicion, DbType.Int32);
                        param.Add("p_lesiones", p.lesiones, DbType.Int32);
                        param.Add("p_apaterno", p.Apaterno, DbType.String);
                        param.Add("p_amaterno", p.Amaterno, DbType.String);
                        param.Add("p_nombres", p.Nombres, DbType.String);
                        param.Add("p_sexo", p.Sexo, DbType.Int32);
                        param.Add("p_fechaNac", p.FechaNac, DbType.Date);
                        param.Add("p_edad", p.Edad, DbType.Int32);
                        param.Add("p_id_nacionalidad", p.IdNacionalidad, DbType.Int32);
                        param.Add("p_id_rolPersona", p.IdRolPersona, DbType.Int32);
                        param.Add("p_observacionesPersona", p.ObservacionesPersona, DbType.String);

                        // Vehículo vacíos
                        param.Add("p_anioModeloVeh", 0, DbType.Int32);
                        param.Add("p_id_tipoVehiculo", 0, DbType.Int32);
                        param.Add("p_id_submarcaVeh", 0, DbType.Int32);
                        param.Add("p_placa", "", DbType.String);
                        param.Add("p_serie", "", DbType.String);
                        param.Add("p_colorVeh", "", DbType.String);
                        param.Add("p_caracteristicasVehiculo", "", DbType.String);

                        // Arma vacíos
                        param.Add("p_id_tipoArma", 0, DbType.Int32);
                        param.Add("p_id_marcaArma", 0, DbType.Int32);
                        param.Add("p_id_modeloArma", 0, DbType.Int32);
                        param.Add("p_id_calibreArma", 0, DbType.Int32);
                        param.Add("p_observacionArma", "", DbType.String);
                        param.Add("p_matriculaArma", "", DbType.String);
                        param.Add("p_tipoAccesorio", "", DbType.String);
                        param.Add("p_cartuchosCantidad", 0, DbType.Int32);
                        param.Add("p_cartuchosDesc", "", DbType.String);
                        param.Add("p_tipoAccesorio2", "", DbType.String);
                        param.Add("p_cargadoresCantidad", 0, DbType.Int32);
                        param.Add("p_cargadoresDesc", "", DbType.String);

                        await con.ExecuteAsync("SP_InsertarDetalleIncidente", param, commandType: CommandType.StoredProcedure, transaction: trans);
                    }
                }

                // VEHICULOS
                if (request.Vehiculos != null)
                {
                    foreach (var v in request.Vehiculos)
                    {
                        var param = new DynamicParameters();
                        param.Add("p_id_incidente", idIncidente, DbType.Int64);
                        // Persona vacíos
                        param.Add("p_condicion", 0, DbType.Int32);
                        param.Add("p_lesiones", 0, DbType.Int32);
                        param.Add("p_apaterno", "", DbType.String);
                        param.Add("p_amaterno", "", DbType.String);
                        param.Add("p_nombres", "", DbType.String);
                        param.Add("p_sexo", 0, DbType.Int32);
                        param.Add("p_fechaNac", null, DbType.Date);
                        param.Add("p_edad", 0, DbType.Int32);
                        param.Add("p_id_nacionalidad", 0, DbType.Int32);
                        param.Add("p_id_rolPersona", 0, DbType.Int32);
                        param.Add("p_observacionesPersona", "", DbType.String);

                        // Vehículo
                        param.Add("p_anioModeloVeh", int.Parse(v.AnioModeloVeh), DbType.Int32);
                        param.Add("p_id_tipoVehiculo", v.IdTipoVehiculo, DbType.Int32);
                        param.Add("p_id_submarcaVeh", v.IdSubmarcaVeh, DbType.Int32);
                        param.Add("p_placa", v.Placa, DbType.String);
                        param.Add("p_serie", v.Serie, DbType.String);
                        param.Add("p_colorVeh", v.ColorVeh, DbType.String);
                        param.Add("p_caracteristicasVehiculo", v.CaracteristicasVehiculo, DbType.String);

                        // Arma vacíos
                        param.Add("p_id_tipoArma", 0, DbType.Int32);
                        param.Add("p_id_marcaArma", 0, DbType.Int32);
                        param.Add("p_id_modeloArma", 0, DbType.Int32);
                        param.Add("p_id_calibreArma", 0, DbType.Int32);
                        param.Add("p_observacionArma", "", DbType.String);
                        param.Add("p_matriculaArma", "", DbType.String);
                        param.Add("p_tipoAccesorio", "", DbType.String);
                        param.Add("p_cartuchosCantidad", 0, DbType.Int32);
                        param.Add("p_cartuchosDesc", "", DbType.String);
                        param.Add("p_tipoAccesorio2", "", DbType.String);
                        param.Add("p_cargadoresCantidad", 0, DbType.Int32);
                        param.Add("p_cargadoresDesc", "", DbType.String);

                        await con.ExecuteAsync("SP_InsertarDetalleIncidente", param, commandType: CommandType.StoredProcedure, transaction: trans);
                    }
                }

                // ARMAS
                if (request.Armas != null)
                {
                    foreach (var a in request.Armas)
                    {
                        var param = new DynamicParameters();
                        param.Add("p_id_incidente", idIncidente, DbType.Int64);
                        // Persona vacíos
                        param.Add("p_condicion", 0, DbType.Int32);
                        param.Add("p_lesiones", 0, DbType.Int32);
                        param.Add("p_apaterno", "", DbType.String);
                        param.Add("p_amaterno", "", DbType.String);
                        param.Add("p_nombres", "", DbType.String);
                        param.Add("p_sexo", 0, DbType.Int32);
                        param.Add("p_fechaNac", null, DbType.Date);
                        param.Add("p_edad", 0, DbType.Int32);
                        param.Add("p_id_nacionalidad", 0, DbType.Int32);
                        param.Add("p_id_rolPersona", 0, DbType.Int32);
                        param.Add("p_observacionesPersona", "", DbType.String);

                        // Vehículo vacíos
                        param.Add("p_anioModeloVeh", 0, DbType.Int32);
                        param.Add("p_id_tipoVehiculo", 0, DbType.Int32);
                        param.Add("p_id_submarcaVeh", 0, DbType.Int32);
                        param.Add("p_placa", "", DbType.String);
                        param.Add("p_serie", "", DbType.String);
                        param.Add("p_colorVeh", "", DbType.String);
                        param.Add("p_caracteristicasVehiculo", "", DbType.String);

                        // Arma
                        param.Add("p_id_tipoArma", a.IdTipoArma, DbType.Int32);
                        param.Add("p_id_marcaArma", a.IdMarcaArma ?? 0, DbType.Int32);
                        param.Add("p_id_modeloArma", a.IdModeloArma ?? 0, DbType.Int32);
                        param.Add("p_id_calibreArma", a.IdCalibreArma ?? 0, DbType.Int32);
                        param.Add("p_observacionArma", a.ObservacionArma, DbType.String);
                        param.Add("p_matriculaArma", a.MatriculaArma, DbType.String);
                        param.Add("p_tipoAccesorio", a.TipoAccesorio, DbType.String);
                        param.Add("p_cartuchosCantidad", string.IsNullOrEmpty(a.CartuchosCantidad) ? 0 : int.Parse(a.CartuchosCantidad), DbType.Int32);
                        param.Add("p_cartuchosDesc", a.CartuchosDesc, DbType.String);
                        param.Add("p_tipoAccesorio2", a.TipoAccesorio2, DbType.String);
                        param.Add("p_cargadoresCantidad", string.IsNullOrEmpty(a.CargadoresCantidad) ? 0 : int.Parse(a.CargadoresCantidad), DbType.Int32);
                        param.Add("p_cargadoresDesc", a.CargadoresDesc, DbType.String);

                        await con.ExecuteAsync("SP_InsertarDetalleIncidente", param, commandType: CommandType.StoredProcedure, transaction: trans);
                    }
                }

                

                trans.Commit();
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }
    }
}
