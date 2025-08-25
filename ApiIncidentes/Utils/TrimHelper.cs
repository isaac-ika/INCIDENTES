namespace ApiIncidentes.Utils
{
    public static class TrimHelper
    {
        
        public static void LimpiarEspacios(object objeto)
        {
            if (objeto == null)
                return;

            var propiedadesString = objeto.GetType().GetProperties()
                .Where(p => p.PropertyType == typeof(string) && p.CanRead && p.CanWrite);

            foreach (var prop in propiedadesString)
            {
                var valor = (string?)prop.GetValue(objeto);
                if (valor != null)
                    prop.SetValue(objeto, valor.Trim());
            }

          
            var propiedadesObjeto = objeto.GetType().GetProperties()
                .Where(p => p.CanRead && p.CanWrite && !p.PropertyType.IsPrimitive && p.PropertyType != typeof(string));

            foreach (var prop in propiedadesObjeto)
            {
                var valor = prop.GetValue(objeto);
                if (valor == null) continue;
                if (valor is System.Collections.IEnumerable lista && !(valor is string))
                {
                    foreach (var item in lista)
                        LimpiarEspacios(item);
                }
                else
                {
                    LimpiarEspacios(valor);
                }
            }
        }
    }
}
