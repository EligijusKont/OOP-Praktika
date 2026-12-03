using System.Globalization;
using Microsoft.Data.Sqlite;

namespace SportClub.Data;

internal static class DbValue
{
    private const string DateFormat = "yyyy-MM-dd";
    private const string DateTimeFormat = "yyyy-MM-dd HH:mm:ss";

    public static object ToDb(object? value) => value switch
    {
        null => DBNull.Value,
        DateOnly date => date.ToString(DateFormat, CultureInfo.InvariantCulture),
        DateTime dateTime => dateTime.ToString(DateTimeFormat, CultureInfo.InvariantCulture),
        bool flag => flag ? 1 : 0,
        Enum enumValue => enumValue.ToString(),
        _ => value
    };

    public static string ReadText(this SqliteDataReader reader, string column) =>
        reader.GetString(reader.GetOrdinal(column));

    public static string? ReadTextOrNull(this SqliteDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? null : reader.GetString(ordinal);
    }

    public static int ReadInt(this SqliteDataReader reader, string column) =>
        reader.GetInt32(reader.GetOrdinal(column));

    public static int? ReadIntOrNull(this SqliteDataReader reader, string column)
    {
        var ordinal = reader.GetOrdinal(column);
        return reader.IsDBNull(ordinal) ? null : reader.GetInt32(ordinal);
    }

    public static bool ReadBool(this SqliteDataReader reader, string column) =>
        reader.ReadInt(column) != 0;

    public static DateOnly ReadDate(this SqliteDataReader reader, string column) =>
        DateOnly.ParseExact(reader.ReadText(column), DateFormat, CultureInfo.InvariantCulture);

    public static DateTime ReadDateTime(this SqliteDataReader reader, string column) =>
        DateTime.ParseExact(reader.ReadText(column), DateTimeFormat, CultureInfo.InvariantCulture);

    public static TEnum ReadEnum<TEnum>(this SqliteDataReader reader, string column) where TEnum : struct, Enum =>
        Enum.Parse<TEnum>(reader.ReadText(column));
}
