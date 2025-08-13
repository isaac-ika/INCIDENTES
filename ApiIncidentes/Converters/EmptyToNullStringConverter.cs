using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace ApiIncidentes.Converters
{
    /// <summary>
    /// Convierte cadenas vacías ("") a null al deserializar.
    /// Si la cadena tiene contenido, la deja intacta.
    /// </summary>
    public class EmptyToNullStringConverter : JsonConverter<string?>
    {
        public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            var s = reader.GetString();
            return string.IsNullOrWhiteSpace(s) ? null : s;
        }

        public override void Write(Utf8JsonWriter writer, string? value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value);
        }
    }
}
