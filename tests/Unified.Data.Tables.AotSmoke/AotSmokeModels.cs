using System.Text.Json.Serialization;
using Unified.Data.Tables;

namespace Unified.Data.Tables.AotSmoke;

[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    PropertyNameCaseInsensitive = true,
    UseStringEnumConverter = true,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull)]
[JsonSerializable(typeof(string))]
[JsonSerializable(typeof(List<string>))]
[JsonSerializable(typeof(List<Language>))]
[JsonSerializable(typeof(Dictionary<string, string>))]
[JsonSerializable(typeof(Address))]
[JsonSerializable(typeof(Contact))]
internal sealed partial class AotJsonContext : JsonSerializerContext;

public enum Language { English, Ukrainian, German }

public enum Proficiency { Beginner, Advanced }

public sealed class Address
{
    public string City { get; set; } = string.Empty;
    public string Zip { get; set; } = string.Empty;
}

public sealed class StudentModel : Entity
{
    public string Name { get; set; } = string.Empty;
    public Language Language { get; set; }
    public Proficiency Proficiency { get; set; }
    public decimal Balance { get; set; }
    public int Rank { get; set; }
    public bool Blocked { get; set; }
    public Address Home { get; set; } = new();
    public List<string> Tags { get; set; } = [];
    public List<Language> Languages { get; set; } = [];
    public Dictionary<string, string> Attributes { get; set; } = [];
    public Contact? Contact { get; set; }
}

public sealed record Contact(string FullName, int Age);

public sealed class PaymentModel : Entity
{
    public string Student { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime? Date { get; set; }
}

public sealed class TimeRecord : Entity
{
    public DateTimeOffset Date { get; set; }
    public int DurationMinutes { get; set; }
    public decimal HourlyPrice { get; set; }
}

public sealed class Document : Entity
{
    [TableValueSplit(SplitEncoding.Text)]
    public string Body { get; set; } = string.Empty;
}

public sealed class JsonSplitDocument : Entity
{
    [TableValueSplit(SplitEncoding.Text)]
    public List<string> Values { get; set; } = [];
}

public sealed class Unregistered : Entity
{
    public string Value { get; set; } = string.Empty;
}
