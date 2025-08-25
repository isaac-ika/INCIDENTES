using ApiIncidentes.Infrastructure;
using ApiIncidentes.Models.Dtos;
using ApiIncidentes.Repositories.Interfaces;
using ApiIncidentes.Utils;
using Dapper;
using System;
using System.Data;
using System.Threading.Tasks;

namespace ApiIncidentes.Repositories
{
    public class PerVehArmRepository : IPerVehArmRepository
    {
        private readonly IMySqlConnectionFactory _factory;
        public PerVehArmRepository(IMySqlConnectionFactory factory) => _factory = factory;

        private static object? ToDb(object? value)
            => value is string s && string.IsNullOrWhiteSpace(s) ? null : value;

        public async Task<string> GuardarAsync(PerVehArm request)
        {
            await using var con = _factory.Create();
            await con.OpenAsync();
            using var trans = con.BeginTransaction();

            try
            {
                TrimHelper.LimpiarEspacios(request);

                //PERSONAS
                if (request.personasBandera)
                {
                    foreach (var p in request.Personas ?? [])
                    {
                        var param = new DynamicParameters();
                        param.Add("p_id_incidente", request.idincidente, DbType.Int64);
                        param.Add("p_condicion", p.condicion, DbType.Int32);
                        param.Add("p_lesiones", p.lesiones, DbType.Int32);
                        param.Add("p_apaterno", ToDb(p.Apaterno), DbType.String);
                        param.Add("p_amaterno", ToDb(p.Amaterno), DbType.String);
                        param.Add("p_nombres", ToDb(p.Nombres), DbType.String);
                        param.Add("p_sexo", p.Sexo, DbType.Int32);
                        param.Add("p_fechaNac", p.FechaNac, DbType.Date);
                        param.Add("p_id_nacionalidad", p.IdNacionalidad, DbType.Int32);
                        param.Add("p_id_rolPersona", p.IdRolPersona, DbType.Int32);
                        param.Add("p_menorEdad", p.menorEdad, DbType.Int32);
                        param.Add("p_observacionesPersona", ToDb(p.ObservacionesPersona), DbType.String);

                        await con.ExecuteAsync(
                            "SP_InsertarPersonaIncidente",
                            param, trans, commandType: CommandType.StoredProcedure);
                    }
                }

                if (request.vehiculosBandera)
                {
                    // VEHÍCULOS
                    foreach (var v in request.Vehiculos ?? [])
                    {
                        var param = new DynamicParameters();
                        param.Add("p_id_incidente", request.idincidente, DbType.Int64);
                        param.Add("p_anioModeloVeh", ToDb(v.AnioModeloVeh), DbType.String);
                        param.Add("p_id_tipoVehiculo", v.IdTipoVehiculo, DbType.Int32);
                        param.Add("p_id_submarcaVeh", v.IdSubmarcaVeh, DbType.Int32);
                        param.Add("p_placa", ToDb(v.Placa), DbType.String);
                        param.Add("p_serie", ToDb(v.Serie), DbType.String);
                        param.Add("p_colorVeh", ToDb(v.ColorVeh), DbType.String);
                        param.Add("p_caracteristicasVehiculo", ToDb(v.CaracteristicasVehiculo), DbType.String);

                        await con.ExecuteAsync(
                            "SP_InsertarVehiculoIncidente",
                            param, trans, commandType: CommandType.StoredProcedure);
                    }
                }


                // ARMAS

                if (request.armasBandera) { 
                    foreach (var a in request.Armas ?? [])
                    {
                        var param = new DynamicParameters();
                        param.Add("p_id_incidente", request.idincidente, DbType.Int64);
                        param.Add("p_id_tipoArma", a.IdTipoArma, DbType.Int32);
                        param.Add("p_id_marcaArma", a.IdMarcaArma, DbType.Int32);
                        param.Add("p_id_modeloArma", a.IdModeloArma, DbType.Int32);
                        param.Add("p_id_calibreArma", a.IdCalibreArma, DbType.Int32);
                        param.Add("p_observacionArma", ToDb(a.ObservacionArma), DbType.String);
                        param.Add("p_matriculaArma", ToDb(a.MatriculaArma), DbType.String);
                        param.Add("p_tipoAccesorio", ToDb(a.TipoAccesorio), DbType.String);
                        param.Add("p_cartuchosCantidad", ToDb(a.CartuchosCantidad), DbType.String);
                        param.Add("p_cartuchosDesc", ToDb(a.CartuchosDesc), DbType.String);
                        param.Add("p_tipoAccesorio2", ToDb(a.TipoAccesorio2), DbType.String);
                        param.Add("p_cargadoresCantidad", ToDb(a.CargadoresCantidad), DbType.String);
                        param.Add("p_cargadoresDesc", ToDb(a.CargadoresDesc), DbType.String);

                        await con.ExecuteAsync(
                            "SP_InsertarArmaIncidente",
                            param, trans, commandType: CommandType.StoredProcedure);
                    }
                 }   

                await trans.CommitAsync();
                return "OK";
            }
            catch
            {
                await trans.RollbackAsync();
                throw;
            }
        }
    }
}
