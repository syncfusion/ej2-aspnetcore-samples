using System.Reflection;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;

/// <summary>
/// Generates display metadata for API properties and Events already resolved from Razor samples.
/// </summary>
internal static class ApiMetadataProcessor
{
    public static void GenerateResolved(
        Dictionary<string, Dictionary<string, CategorizedApiMembers>> resolvedMap,
        ApiAssemblyCatalog catalog,
        string outputFile)
    {
        Dictionary<string, HashSet<string>> collected = new(StringComparer.OrdinalIgnoreCase);

        foreach (Dictionary<string, CategorizedApiMembers> route in resolvedMap.Values)
        {
            foreach ((string className, CategorizedApiMembers members) in route)
            {
                if (!collected.TryGetValue(className, out HashSet<string>? names))
                {
                    names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    collected[className] = names;
                }
                foreach (string name in members.Properties) names.Add(name);
                foreach (string name in members.Events) names.Add(name);
            }
        }

        Dictionary<string, string[]> requests = collected.ToDictionary(
            item => item.Key,
            item => item.Value.ToArray(),
            StringComparer.OrdinalIgnoreCase);

        WriteOutput(Path.GetFullPath(outputFile), BuildApiTable(requests, catalog));
        Console.WriteLine("[API] Metadata generation completed successfully.");
    }

    private static Dictionary<string, Dictionary<string, ApiRecord>> BuildApiTable(
        Dictionary<string, string[]> requests,
        ApiAssemblyCatalog catalog)
    {
        Dictionary<string, Dictionary<string, ApiRecord>> table = new(StringComparer.Ordinal);
        foreach (KeyValuePair<string, string[]> request in requests)
        {
            CatalogType? type = catalog.FindComponent(request.Key);
            if (type == null) continue;

            IReadOnlyList<PropertyInfo> properties = catalog.GetEligibleProperties(type);
            Dictionary<string, ApiRecord> records = new(StringComparer.Ordinal);
            HashSet<string> processed = new(StringComparer.OrdinalIgnoreCase);

            foreach (string member in request.Value ?? Array.Empty<string>())
            {
                if (string.IsNullOrWhiteSpace(member) || !processed.Add(member)) continue;
                string normalized = ApiAssemblyCatalog.Normalize(member);
                PropertyInfo? property = properties.FirstOrDefault(item =>
                    ApiAssemblyCatalog.Normalize(item.Name) == normalized);
                if (property == null) continue;

                string key = $"P:{type.Type.FullName}.{property.Name}";
                if (!type.Documentation.TryGetValue(key, out XElement? documentation) ||
                    documentation.Elements("exclude").Any()) continue;

                string description = string.Join(" ", new[]
                {
                    ReadXmlText(documentation.Element("summary")),
                    ReadXmlText(documentation.Element("value"))
                }.Where(value => !string.IsNullOrWhiteSpace(value)));

                string fullName = type.Type.FullName!;
                records[member] = new ApiRecord
                {
                    Name = member,
                    Type = GetFriendlyTypeName(property.PropertyType),
                    Description = ToHtml(description),
                    Link = "https://help.syncfusion.com/cr/aspnetcore-js2/" +
                        fullName + ".html#" + fullName.Replace('.', '_') + "_" + property.Name
                };
            }
            if (records.Count > 0) table[request.Key] = records;
        }
        return table;
    }

    private static string ReadXmlText(XElement? element) =>
        element == null ? string.Empty : Regex.Replace(element.Value, @"\s+", " ").Trim();

    private static string GetFriendlyTypeName(Type type)
    {
        Type? nullable = Nullable.GetUnderlyingType(type);
        if (nullable != null) return GetFriendlyTypeName(nullable);
        if (type == typeof(bool)) return "boolean";
        if (type == typeof(string) || type == typeof(char)) return "string";
        if (type == typeof(object)) return "Object";
        if (type == typeof(byte) || type == typeof(short) || type == typeof(int) ||
            type == typeof(long) || type == typeof(float) || type == typeof(double) ||
            type == typeof(decimal)) return "number";
        if (type.IsArray) return GetFriendlyTypeName(type.GetElementType() ?? typeof(object)) + "[]";
        if (type.IsGenericType)
        {
            string name = type.Name.Split('`')[0];
            return $"{name}<{string.Join(", ", type.GetGenericArguments().Select(GetFriendlyTypeName))}>";
        }
        return type.Name;
    }

    private static string ToHtml(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return string.Empty;
        string encoded = System.Net.WebUtility.HtmlEncode(value);
        encoded = Regex.Replace(encoded, @"\[([^\]]+)\]\((https?://[^\s)]+)\)", match =>
            "<a href=\"" + match.Groups[2].Value +
            "\" target=\"_blank\" rel=\"noopener noreferrer\">" +
            match.Groups[1].Value + "</a>", RegexOptions.IgnoreCase);
        encoded = Regex.Replace(encoded, @"`([^`]+)`", "<code>$1</code>");
        return "<p>" + encoded + "</p>";
    }

    private static void WriteOutput(
        string outputPath,
        Dictionary<string, Dictionary<string, ApiRecord>> table)
    {
        string? directory = Path.GetDirectoryName(outputPath);
        if (!string.IsNullOrWhiteSpace(directory)) Directory.CreateDirectory(directory);
        JsonSerializerOptions options = new()
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };
        File.WriteAllText(outputPath, JsonSerializer.Serialize(table, options),
            new System.Text.UTF8Encoding(false));
    }
}

internal sealed class ApiRecord
{
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Link { get; set; } = string.Empty;
}
