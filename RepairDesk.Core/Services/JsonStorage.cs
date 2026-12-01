using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using RepairDesk.Core.Models;

namespace RepairDesk.Core.Services;

public class JsonStorage(string path)
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters = { new JsonStringEnumConverter() }
    };

    public bool Exists => File.Exists(path);

    public RepairData Load()
    {
        try
        {
            var data = JsonSerializer.Deserialize<RepairData>(File.ReadAllText(path), Options);
            if (data?.Users is null || data.Tickets is null)
                throw new InvalidDataException("У файлі даних немає потрібних розділів.");
            return data;
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException("Файл даних пошкоджено.", ex);
        }
    }

    /// <summary>Спершу пише тимчасовий файл, щоб збій не знищив попередні дані.</summary>
    public void Save(RepairData data)
    {
        var temp = path + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(data, Options));
        File.Move(temp, path, overwrite: true);
    }
}
