using System.Text.Json;
using System.Text.Json.Serialization;
using CarRental.Domain.Enums;

namespace CarRental.API;

internal sealed class VehicleCategoryConverter : JsonConverter<VehicleCategory>
{
    private static readonly Dictionary<string, VehicleCategory> Categories =
        Enum.GetValues<VehicleCategory>().ToDictionary(category => category.ToString(), StringComparer.OrdinalIgnoreCase);

    public override VehicleCategory Read(ref Utf8JsonReader reader, Type type, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String && Categories.TryGetValue(reader.GetString()!, out var category))
            return category;

        throw new JsonException("Choose exactly one vehicle category.");
    }

    public override void Write(Utf8JsonWriter writer, VehicleCategory value, JsonSerializerOptions options) =>
        writer.WriteStringValue(value.ToString());
}
