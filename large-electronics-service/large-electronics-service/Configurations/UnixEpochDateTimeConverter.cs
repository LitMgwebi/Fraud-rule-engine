namespace large_electronics_service.Configurations;

using System;
using System.Text.Json;
using System.Text.Json.Serialization;

public sealed class UnixEpochDateTimeConverter : JsonConverter<DateTime>
{
    public override DateTime Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.Number)
        {
            var seconds = reader.GetDouble();
            return DateTimeOffset
                .FromUnixTimeSeconds((long)seconds)
                .UtcDateTime;
        }

        if (reader.TokenType == JsonTokenType.String)
        {
            return DateTime.Parse(
                reader.GetString()!,
                null,
                System.Globalization.DateTimeStyles.RoundtripKind
            );
        }

        throw new JsonException("Invalid DateTime format");
    }

    public override void Write(
        Utf8JsonWriter writer,
        DateTime value,
        JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToUniversalTime());
    }
}
