using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CaseTestQuestor.API.Converters;

/// <summary>
/// O System.Text.Json do .NET 6 não suporta DateOnly nativamente (só a partir do .NET 7).
/// Este conversor lê/escreve no formato ISO "yyyy-MM-dd".
/// </summary>
public class DateOnlyJsonConverter : JsonConverter<DateOnly>
{
    private const string Format = "yyyy-MM-dd";

    public override DateOnly Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        => DateOnly.ParseExact(reader.GetString()!, Format, CultureInfo.InvariantCulture);

    public override void Write(Utf8JsonWriter writer, DateOnly value, JsonSerializerOptions options)
        => writer.WriteStringValue(value.ToString(Format, CultureInfo.InvariantCulture));
}
