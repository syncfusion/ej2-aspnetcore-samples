using System.ComponentModel;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;

/// <summary>
/// Extracts root EJ2 components and their root-level API candidates from Razor samples.
/// Final public API names are resolved later by <see cref="ApiNameResolver"/>.
/// </summary>
internal static class CshtmlApiExtractor
{
    private static readonly HashSet<string> ExcludedRootAttributes =
        new(StringComparer.OrdinalIgnoreCase) { "id", "class", "style" };

    public static Dictionary<string, Dictionary<string, string[]>> ExtractDirectory(
        string samplesDirectory)
    {
        string samplesPath = Path.GetFullPath(samplesDirectory);
        if (!Directory.Exists(samplesPath))
        {
            throw new DirectoryNotFoundException(
                $"CSHTML samples directory was not found: {samplesPath}");
        }

        Dictionary<string, Dictionary<string, string[]>> result =
            new(StringComparer.OrdinalIgnoreCase);

        foreach (string file in Directory
            .EnumerateFiles(samplesPath, "*.cshtml", SearchOption.AllDirectories)
            .OrderBy(path => path, StringComparer.OrdinalIgnoreCase))
        {
            Dictionary<string, string[]> sampleApis = ExtractFile(file);
            if (sampleApis.Count == 0)
            {
                continue;
            }

            string relativePath = Path.GetRelativePath(samplesPath, file);
            string route = Path.ChangeExtension(relativePath, null)!
                .Replace(Path.DirectorySeparatorChar, '/')
                .Replace(Path.AltDirectorySeparatorChar, '/')
                .ToLowerInvariant();

            result[route] = sampleApis;
        }

        return result;
    }

    internal static Dictionary<string, string[]> ExtractFile(string cshtmlFile)
    {
        string source = File.ReadAllText(Path.GetFullPath(cshtmlFile));
        List<RazorTag> tags = ParseTags(source);
        OrderedApiMap result = new();

        foreach (RazorTag root in tags.Where(tag =>
            !tag.IsClosing &&
            tag.Name.StartsWith("ejs-", StringComparison.OrdinalIgnoreCase)))
        {
            string rawComponentName = root.Name[4..];

            foreach (string attribute in root.Attributes)
            {
                if (!ExcludedRootAttributes.Contains(attribute) &&
                    !attribute.StartsWith("@", StringComparison.Ordinal) &&
                    IsValidApiCandidate(attribute))
                {
                    result.Add(rawComponentName, NormalizeCandidate(attribute));
                }
            }

            // Only direct EJ2 child tags represent properties of the root component.
            // Descendants such as e-grid-column, e-series-marker and item attributes
            // belong to nested objects and are intentionally not promoted.
            foreach (RazorTag child in tags.Where(tag =>
                !tag.IsClosing && ReferenceEquals(tag.Parent, root)))
            {
                string? candidate = GetDirectChildCandidate(root, child);
                if (!string.IsNullOrWhiteSpace(candidate))
                {
                    result.Add(rawComponentName, candidate);
                }
            }
        }

        return result.ToDictionary();
    }

    private static string? GetDirectChildCandidate(RazorTag root, RazorTag child)
    {
        string component = root.Name[4..];
        string name = child.Name;
        string matchingPrefix = "e-" + component + "-";

        if (name.StartsWith(matchingPrefix, StringComparison.OrdinalIgnoreCase))
        {
            return NormalizeCandidate(name[matchingPrefix.Length..]);
        }

        // EJ2 uses shared child tags for some controls, for example:
        // e-series-collection under ejs-chart.
        if (name.StartsWith("e-", StringComparison.OrdinalIgnoreCase))
        {
            return NormalizeCandidate(name[2..]);
        }

        return null;
    }

    private static bool IsValidApiCandidate(string value)
    {
        if (string.IsNullOrWhiteSpace(value) ||
            (!char.IsLetter(value[0]) && value[0] != '_'))
        {
            return false;
        }

        for (int index = 1; index < value.Length; index++)
        {
            char current = value[index];
            if (!char.IsLetterOrDigit(current) &&
                current != '_' &&
                current != '-')
            {
                return false;
            }
        }

        return true;
    }

    private static string NormalizeCandidate(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return string.Empty;
        }

        if (!value.Contains('-') && !value.Contains('_') && !value.Contains(':'))
        {
            return char.ToLowerInvariant(value[0]) + value[1..];
        }

        string[] parts = value.Split(
            new[] { '-', '_', ':' },
            StringSplitOptions.RemoveEmptyEntries);

        StringBuilder builder = new();
        builder.Append(parts[0].ToLowerInvariant());

        foreach (string part in parts.Skip(1))
        {
            builder.Append(char.ToUpperInvariant(part[0]));
            if (part.Length > 1)
            {
                builder.Append(part[1..]);
            }
        }

        return builder.ToString();
    }

    private static List<RazorTag> ParseTags(string source)
    {
        List<RazorTag> tags = new();
        Stack<RazorTag> openTags = new();
        int index = 0;

        while (index < source.Length)
        {
            int start = source.IndexOf('<', index);
            if (start < 0) break;

            if (source.AsSpan(start).StartsWith("<!--"))
            {
                int commentEnd = source.IndexOf("-->", start + 4, StringComparison.Ordinal);
                index = commentEnd < 0 ? source.Length : commentEnd + 3;
                continue;
            }

            int end = FindTagEnd(source, start + 1);
            if (end < 0) break;

            RazorTag? tag = ParseTag(source[(start + 1)..end], start, end);
            if (tag != null)
            {
                if (tag.IsClosing)
                {
                    CloseTag(openTags, tag);
                }
                else
                {
                    tag.Parent = openTags.Count > 0 ? openTags.Peek() : null;
                    tags.Add(tag);
                    if (!tag.IsSelfClosing)
                    {
                        openTags.Push(tag);
                    }
                }
            }

            index = end + 1;
        }

        return tags;
    }

    private static int FindTagEnd(string source, int start)
    {
        char attributeQuote = '\0';

        for (int index = start; index < source.Length; index++)
        {
            char current = source[index];

            if (attributeQuote != '\0')
            {
                if (current == '@' && index + 1 < source.Length && source[index + 1] == '(')
                {
                    index = FindRazorExpressionEnd(source, index + 1);
                    continue;
                }

                if (current == attributeQuote &&
                    (index == 0 || source[index - 1] != '\\') &&
                    IsAttributeQuoteTerminator(source, index + 1))
                {
                    attributeQuote = '\0';
                }

                continue;
            }

            if (current is '\'' or '"')
            {
                attributeQuote = current;
            }
            else if (current == '>')
            {
                return index;
            }
        }

        return -1;
    }

    private static bool IsAttributeQuoteTerminator(string source, int nextIndex)
    {
        if (nextIndex >= source.Length) return true;
        char next = source[nextIndex];
        return char.IsWhiteSpace(next) || next is '/' or '>';
    }

    private static int FindRazorExpressionEnd(string source, int openingParenthesisIndex)
    {
        int depth = 0;
        char stringQuote = '\0';
        bool verbatimString = false;

        for (int index = openingParenthesisIndex; index < source.Length; index++)
        {
            char current = source[index];

            if (stringQuote != '\0')
            {
                if (verbatimString && current == '"' &&
                    index + 1 < source.Length && source[index + 1] == '"')
                {
                    index++;
                    continue;
                }

                if (current == stringQuote &&
                    (verbatimString || index == 0 || source[index - 1] != '\\'))
                {
                    stringQuote = '\0';
                    verbatimString = false;
                }
                continue;
            }

            if (current == '@' && index + 1 < source.Length && source[index + 1] == '"')
            {
                stringQuote = '"';
                verbatimString = true;
                index++;
                continue;
            }

            if (current is '\'' or '"')
            {
                stringQuote = current;
            }
            else if (current == '(')
            {
                depth++;
            }
            else if (current == ')' && --depth == 0)
            {
                return index;
            }
        }

        return source.Length - 1;
    }

    private static RazorTag? ParseTag(string raw, int start, int end)
    {
        string content = raw.Trim();
        if (content.Length == 0 || content[0] is '!' or '?') return null;

        bool closing = content.StartsWith('/');
        bool selfClosing = content.EndsWith('/');
        if (closing) content = content[1..].TrimStart();
        if (selfClosing) content = content[..^1].TrimEnd();

        int nameEnd = 0;
        while (nameEnd < content.Length && !char.IsWhiteSpace(content[nameEnd])) nameEnd++;
        if (nameEnd == 0) return null;

        string name = content[..nameEnd];
        if (!name.StartsWith("ejs-", StringComparison.OrdinalIgnoreCase) &&
            !name.StartsWith("e-", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        List<string> attributes = closing ? new() : ParseAttributes(content[nameEnd..]);
        return new RazorTag(name, attributes, start, end, closing, selfClosing);
    }

    private static List<string> ParseAttributes(string source)
    {
        List<string> names = new();
        int index = 0;

        while (index < source.Length)
        {
            while (index < source.Length && char.IsWhiteSpace(source[index])) index++;
            if (index >= source.Length) break;

            int nameStart = index;
            while (index < source.Length && !char.IsWhiteSpace(source[index]) && source[index] != '=') index++;
            string name = source[nameStart..index].Trim();
            while (index < source.Length && char.IsWhiteSpace(source[index])) index++;

            if (index < source.Length && source[index] == '=')
            {
                index++;
                while (index < source.Length && char.IsWhiteSpace(source[index])) index++;
                SkipValue(source, ref index);
            }

            if (!string.IsNullOrWhiteSpace(name)) names.Add(name);
        }

        return names;
    }

    private static void SkipValue(string source, ref int index)
    {
        if (index >= source.Length) return;

        if (source[index] is '\'' or '"')
        {
            char quote = source[index++];
            while (index < source.Length)
            {
                if (source[index] == '@' && index + 1 < source.Length && source[index + 1] == '(')
                {
                    index = FindRazorExpressionEnd(source, index + 1) + 1;
                    continue;
                }

                if (source[index] == quote &&
                    (index == 0 || source[index - 1] != '\\') &&
                    IsAttributeQuoteTerminator(source, index + 1))
                {
                    index++;
                    return;
                }
                index++;
            }
            return;
        }

        while (index < source.Length && !char.IsWhiteSpace(source[index])) index++;
    }

    private static void CloseTag(Stack<RazorTag> openTags, RazorTag closing)
    {
        while (openTags.Count > 0)
        {
            RazorTag candidate = openTags.Pop();
            if (candidate.Name.Equals(closing.Name, StringComparison.OrdinalIgnoreCase))
            {
                return;
            }
        }
    }

    private sealed class OrderedApiMap
    {
        private readonly Dictionary<string, List<string>> values = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, HashSet<string>> lookups = new(StringComparer.OrdinalIgnoreCase);
        private readonly List<string> order = new();

        public void Add(string component, string member)
        {
            if (string.IsNullOrWhiteSpace(component) || string.IsNullOrWhiteSpace(member)) return;
            if (!values.ContainsKey(component))
            {
                values[component] = new();
                lookups[component] = new(StringComparer.OrdinalIgnoreCase);
                order.Add(component);
            }
            if (lookups[component].Add(member)) values[component].Add(member);
        }

        public Dictionary<string, string[]> ToDictionary()
        {
            Dictionary<string, string[]> result = new(StringComparer.Ordinal);
            foreach (string component in order) result[component] = values[component].ToArray();
            return result;
        }
    }

    private sealed class RazorTag
    {
        public RazorTag(string name, List<string> attributes, int start, int end, bool closing, bool selfClosing)
        {
            Name = name;
            Attributes = attributes;
            StartIndex = start;
            EndIndex = end;
            IsClosing = closing;
            IsSelfClosing = selfClosing;
        }

        public string Name { get; }
        public List<string> Attributes { get; }
        public int StartIndex { get; }
        public int EndIndex { get; }
        public bool IsClosing { get; }
        public bool IsSelfClosing { get; }
        public RazorTag? Parent { get; set; }
    }
}

/// <summary>
/// Loads public Syncfusion EJ2 types and adjacent XML documentation from the exact
/// packages restored for the sample-browser project.
/// </summary>
internal sealed class ApiAssemblyCatalog
{
    private readonly List<CatalogType> types;

    private ApiAssemblyCatalog(List<CatalogType> types)
    {
        this.types = types;
    }

    public static ApiAssemblyCatalog Load(string projectAssetsFile)
    {
        string assetsPath = Path.GetFullPath(projectAssetsFile);
        if (!File.Exists(assetsPath))
        {
            throw new FileNotFoundException("project.assets.json was not found.", assetsPath);
        }

        List<AssemblyLocation> locations = FindAssemblyLocations(assetsPath);
        ConfigureResolution(locations);

        List<CatalogType> publicTypes = new();

        foreach (AssemblyLocation location in locations.Where(item => item.ScanTypes))
        {
            try
            {
                Assembly assembly = AssemblyLoadContext.Default.LoadFromAssemblyPath(location.DllPath);
                Dictionary<string, XElement> documentation = LoadDocumentation(location.XmlPath);

                foreach (Type type in GetLoadableTypes(assembly))
                {
                    if (IsEligibleType(type))
                    {
                        publicTypes.Add(new CatalogType(type, documentation));
                    }
                }
            }
            catch
            {
                // Skip assemblies that cannot be loaded in the current process.
            }
        }

        Console.WriteLine($"[API] Public types loaded: {publicTypes.Count}");
        return new ApiAssemblyCatalog(publicTypes);
    }

    public CatalogType? FindComponent(string rawName)
    {
        string normalized = Normalize(rawName);

        return types
            .Where(item => Normalize(item.Type.Name) == normalized)
            .OrderBy(item => item.Type.Name.EndsWith("Settings", StringComparison.Ordinal) ? 1 : 0)
            .ThenBy(item => item.Type.FullName, StringComparer.Ordinal)
            .FirstOrDefault();
    }

    public IReadOnlyList<PropertyInfo> GetEligibleProperties(CatalogType component)
    {
        return component.Type
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(property => IsEligibleProperty(component, property))
            .ToArray();
    }

    public PropertyInfo? FindEligibleProperty(CatalogType component, string propertyName)
    {
        PropertyInfo? property = component.Type.GetProperty(
            propertyName,
            BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

        return property != null && IsEligibleProperty(component, property)
            ? property
            : null;
    }

    public CatalogType? FindNestedType(CatalogType component, string rawCandidate)
    {
        string componentName = Normalize(component.Type.Name);
        string candidate = Normalize(rawCandidate);

        return types
            .Where(item =>
            {
                string typeName = Normalize(item.Type.Name);
                return typeName == componentName + candidate ||
                       typeName == candidate ||
                       typeName.EndsWith(candidate, StringComparison.Ordinal) ||
                       typeName.EndsWith(componentName + candidate, StringComparison.Ordinal);
            })
            .OrderBy(item => Normalize(item.Type.Name) == componentName + candidate ? 0 : 1)
            .ThenBy(item => item.Type.FullName, StringComparer.Ordinal)
            .FirstOrDefault();
    }

    public static string Normalize(string value)
    {
        return new string(value
            .Where(char.IsLetterOrDigit)
            .Select(char.ToLowerInvariant)
            .ToArray());
    }

    private static bool IsEligibleProperty(CatalogType component, PropertyInfo property)
    {
        if (property.GetIndexParameters().Length > 0 ||
            property.GetCustomAttribute<ObsoleteAttribute>() != null)
        {
            return false;
        }

        MethodInfo? getter = property.GetMethod;
        MethodInfo? setter = property.SetMethod;
        if (getter?.IsPublic != true && setter?.IsPublic != true)
        {
            return false;
        }

        EditorBrowsableAttribute? browsable =
            property.GetCustomAttribute<EditorBrowsableAttribute>();

        if (browsable?.State == EditorBrowsableState.Never)
        {
            return false;
        }

        string documentationKey =
            $"P:{component.Type.FullName}.{property.Name}";

        return component.Documentation.TryGetValue(
                   documentationKey,
                   out XElement? documentation) &&
               !documentation.Elements("exclude").Any();
    }

    private static List<AssemblyLocation> FindAssemblyLocations(string assetsPath)
    {
        using JsonDocument document = JsonDocument.Parse(File.ReadAllText(assetsPath));
        JsonElement root = document.RootElement;

        List<string> packageFolders = root.GetProperty("packageFolders")
            .EnumerateObject()
            .Select(property => property.Name)
            .ToList();

        JsonElement libraries = root.GetProperty("libraries");
        HashSet<string> processed = new(StringComparer.OrdinalIgnoreCase);
        List<AssemblyLocation> result = new();

        foreach (JsonProperty entry in libraries.EnumerateObject())
        {
            JsonElement library = entry.Value;

            if (!library.TryGetProperty("type", out JsonElement type) ||
                type.GetString() != "package" ||
                !library.TryGetProperty("path", out JsonElement path))
            {
                continue;
            }

            string packageName = entry.Name.Split('/')[0];
            string relativePath = path.GetString() ?? string.Empty;

            foreach (string packageFolder in packageFolders)
            {
                string packagePath = Path.Combine(
                    packageFolder,
                    relativePath.Replace('/', Path.DirectorySeparatorChar));

                string libPath = Path.Combine(packagePath, "lib");
                if (!Directory.Exists(libPath))
                {
                    continue;
                }

                DirectoryInfo? framework = SelectFrameworkDirectory(libPath);
                if (framework == null)
                {
                    continue;
                }

                foreach (FileInfo dll in framework.GetFiles("*.dll"))
                {
                    if (!processed.Add(dll.FullName))
                    {
                        continue;
                    }

                    result.Add(new AssemblyLocation(
                        dll.FullName,
                        Path.ChangeExtension(dll.FullName, ".xml"),
                        packageName.StartsWith(
                            "Syncfusion.AspNetCore.",
                            StringComparison.OrdinalIgnoreCase)));
                }

                break;
            }
        }

        return result;
    }

    private static DirectoryInfo? SelectFrameworkDirectory(string libPath)
    {
        string[] preferred =
        {
            "net11.0", "net10.0", "net8.0"
        };

        DirectoryInfo[] directories = new DirectoryInfo(libPath).GetDirectories();

        foreach (string framework in preferred)
        {
            DirectoryInfo? match = directories.FirstOrDefault(directory =>
                directory.Name.Equals(framework, StringComparison.OrdinalIgnoreCase));

            if (match != null)
            {
                return match;
            }
        }

        return directories.FirstOrDefault();
    }

    private static void ConfigureResolution(List<AssemblyLocation> locations)
    {
        Dictionary<string, string> lookup = locations
            .GroupBy(
                item => Path.GetFileNameWithoutExtension(item.DllPath),
                StringComparer.OrdinalIgnoreCase)
            .ToDictionary(
                group => group.Key,
                group => group.First().DllPath,
                StringComparer.OrdinalIgnoreCase);

        AssemblyLoadContext.Default.Resolving += (_, assemblyName) =>
        {
            if (assemblyName.Name == null ||
                !lookup.TryGetValue(assemblyName.Name, out string? assemblyPath))
            {
                return null;
            }

            try
            {
                return AssemblyLoadContext.Default.LoadFromAssemblyPath(assemblyPath);
            }
            catch
            {
                // Allow the runtime to continue its normal resolution path.
                return null;
            }
        };
    }

    private static Dictionary<string, XElement> LoadDocumentation(string xmlPath)
    {
        if (!File.Exists(xmlPath))
        {
            return new Dictionary<string, XElement>(StringComparer.Ordinal);
        }

        return XDocument.Load(xmlPath)
            .Descendants("member")
            .Where(member => member.Attribute("name") != null)
            .GroupBy(
                member => member.Attribute("name")!.Value,
                StringComparer.Ordinal)
            .ToDictionary(
                group => group.Key,
                group => group.First(),
                StringComparer.Ordinal);
    }

    private static bool IsEligibleType(Type type)
    {
        if (!type.IsPublic ||
            !type.IsClass ||
            type.IsAbstract ||
            string.IsNullOrWhiteSpace(type.FullName))
        {
            return false;
        }

        if (!type.FullName.StartsWith("Syncfusion.EJ2.", StringComparison.Ordinal) ||
            type.GetCustomAttribute<ObsoleteAttribute>() != null)
        {
            return false;
        }

        return type.GetCustomAttribute<EditorBrowsableAttribute>()?.State !=
               EditorBrowsableState.Never;
    }

    private static IEnumerable<Type> GetLoadableTypes(Assembly assembly)
    {
        try
        {
            return assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException exception)
        {
            // Continue with types loaded successfully when a dependency prevents
            // a complete reflection pass for an assembly.
            return exception.Types.OfType<Type>();
        }
    }

    private sealed record AssemblyLocation(
        string DllPath,
        string XmlPath,
        bool ScanTypes);
}

internal sealed record CatalogType(
    Type Type,
    Dictionary<string, XElement> Documentation);

/// <summary>
/// Stores categorized, documented API properties and event callbacks.
/// Unsupported or undocumented candidates are skipped silently.
/// </summary>
internal sealed class CategorizedApiMembers
{
    public List<string> Properties { get; init; } = new();
    public List<string> Events { get; init; } = new();
    public List<string> Methods { get; init; } = new();
}

/// <summary>
/// Resolves raw TagHelper candidates to canonical, documented public properties and
/// event callbacks on root EJ2 controls. Client-side methods are added later by api-tab.js.
/// </summary>
internal static class ApiNameResolver
{

    public static Dictionary<string, Dictionary<string, CategorizedApiMembers>> Resolve(
        Dictionary<string, Dictionary<string, string[]>> rawMap,
        ApiAssemblyCatalog catalog)
    {
        Dictionary<string, Dictionary<string, CategorizedApiMembers>> result =
            new(StringComparer.OrdinalIgnoreCase);

        foreach ((string route, Dictionary<string, string[]> rawComponents) in rawMap)
        {
            Dictionary<string, CategorizedApiMembers> resolvedComponents =
                new(StringComparer.Ordinal);

            foreach ((string rawComponent, string[] rawCandidates) in rawComponents)
            {
                CatalogType? component = catalog.FindComponent(rawComponent);
                if (component == null)
                {
                    continue;
                }

                IReadOnlyList<PropertyInfo> eligibleProperties =
                    catalog.GetEligibleProperties(component);

                OrderedStringSet properties = new();
                OrderedStringSet events = new();

                foreach (string candidate in rawCandidates)
                {
                    PropertyInfo? property = ResolveProperty(
                        component,
                        candidate,
                        eligibleProperties,
                        catalog);

                    if (property == null)
                    {
                        continue;
                    }

                    string canonicalName = ToCamelCase(property.Name);
                    if (IsEvent(component, property))
                    {
                        events.Add(canonicalName);
                    }
                    else
                    {
                        properties.Add(canonicalName);
                    }
                }

                if (properties.Count > 0 || events.Count > 0)
                {
                    resolvedComponents[component.Type.Name] = new CategorizedApiMembers
                    {
                        Properties = properties.ToList(),
                        Events = events.ToList()
                    };
                }
            }

            if (resolvedComponents.Count > 0)
            {
                result[route] = resolvedComponents;
            }
        }

        return result;
    }

    public static void Write(
        string outputFile,
        Dictionary<string, Dictionary<string, CategorizedApiMembers>> resolvedMap)
    {
        string outputPath = Path.GetFullPath(outputFile);
        string? directory = Path.GetDirectoryName(outputPath);

        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        JsonSerializerOptions options = new()
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        File.WriteAllText(
            outputPath,
            JsonSerializer.Serialize(resolvedMap, options),
            new UTF8Encoding(false));


        Console.WriteLine($"[API] Sample routes resolved: {resolvedMap.Count}");
    }

    private static bool IsEvent(CatalogType component, PropertyInfo property)
    {
        string key = $"P:{component.Type.FullName}.{property.Name}";
        if (!component.Documentation.TryGetValue(key, out XElement? documentation))
        {
            return false;
        }

        string text = Regex.Replace(documentation.Value, @"\s+", " ").Trim();
        return Regex.IsMatch(
            text,
            @"\b(trigger|triggers|triggered|event|fires|fired|invoked)\b",
            RegexOptions.IgnoreCase);
    }

    private static PropertyInfo? ResolveProperty(
        CatalogType component,
        string candidate,
        IReadOnlyList<PropertyInfo> eligibleProperties,
        ApiAssemblyCatalog catalog)
    {
        string normalizedCandidate = ApiAssemblyCatalog.Normalize(candidate);

        PropertyInfo? direct = eligibleProperties.FirstOrDefault(property =>
            ApiAssemblyCatalog.Normalize(property.Name) == normalizedCandidate);

        if (direct != null)
        {
            return direct;
        }

        string normalizedComponentName = ApiAssemblyCatalog.Normalize(component.Type.Name);

        // Some TagHelper attributes omit the component prefix.
        // Example: <ejs-form-builder schema="..."> maps to FormBuilder.FormSchema.
        PropertyInfo? prefixedProperty = eligibleProperties.FirstOrDefault(property =>
            ApiAssemblyCatalog.Normalize(property.Name) ==
            normalizedComponentName + normalizedCandidate);

        if (prefixedProperty != null)
        {
            return prefixedProperty;
        }

        if (normalizedCandidate.StartsWith(normalizedComponentName, StringComparison.Ordinal) &&
            normalizedCandidate.Length > normalizedComponentName.Length)
        {
            string candidateWithoutComponent = normalizedCandidate[normalizedComponentName.Length..];
            PropertyInfo? componentPrefixMatch = eligibleProperties.FirstOrDefault(property =>
                ApiAssemblyCatalog.Normalize(property.Name) == candidateWithoutComponent);
            if (componentPrefixMatch != null)
            {
                return componentPrefixMatch;
            }
        }

        foreach (string alternate in BuildAlternateCandidates(normalizedCandidate))
        {
            PropertyInfo? alternateProperty = eligibleProperties.FirstOrDefault(property =>
                ApiAssemblyCatalog.Normalize(property.Name) == alternate);
            if (alternateProperty != null)
            {
                return alternateProperty;
            }
        }

        CatalogType? nestedType = catalog.FindNestedType(component, candidate);
        if (nestedType != null)
        {
            PropertyInfo? typeMatch = eligibleProperties.FirstOrDefault(property =>
                PropertyTypeMatches(property.PropertyType, nestedType.Type));
            if (typeMatch != null)
            {
                return typeMatch;
            }
        }

        return eligibleProperties.FirstOrDefault(property =>
        {
            Type propertyType = UnwrapPropertyType(property.PropertyType);
            string propertyTypeName = ApiAssemblyCatalog.Normalize(propertyType.Name);
            string componentName = ApiAssemblyCatalog.Normalize(component.Type.Name);
            return propertyTypeName == componentName + normalizedCandidate ||
                   propertyTypeName.EndsWith(normalizedCandidate, StringComparison.Ordinal);
        });
    }

    private static IEnumerable<string> BuildAlternateCandidates(string candidate)
    {
        yield return candidate;
        if (candidate.EndsWith("settings", StringComparison.Ordinal) && candidate.Length > "settings".Length)
            yield return candidate[..^"settings".Length];
        if (candidate.EndsWith("collection", StringComparison.Ordinal) && candidate.Length > "collection".Length)
            yield return candidate[..^"collection".Length];
        if (candidate.EndsWith("seriescollection", StringComparison.Ordinal))
            yield return "series";
    }

    private static bool PropertyTypeMatches(Type propertyType, Type nestedType)
    {
        Type unwrapped = UnwrapPropertyType(propertyType);
        if (unwrapped == nestedType) return true;
        if (propertyType.IsArray) return propertyType.GetElementType() == nestedType;
        if (propertyType.IsGenericType) return propertyType.GetGenericArguments().Any(type => type == nestedType);
        return ApiAssemblyCatalog.Normalize(unwrapped.Name) == ApiAssemblyCatalog.Normalize(nestedType.Name);
    }

    private static Type UnwrapPropertyType(Type type)
    {
        Type? nullable = Nullable.GetUnderlyingType(type);
        if (nullable != null) type = nullable;
        if (type.IsArray) return type.GetElementType() ?? type;
        if (type.IsGenericType && type.GetGenericArguments().Length == 1) return type.GetGenericArguments()[0];
        return type;
    }

    private static string ToCamelCase(string value)
    {
        if (string.IsNullOrEmpty(value)) return value;
        int leadingUppercase = 0;
        while (leadingUppercase < value.Length && char.IsUpper(value[leadingUppercase])) leadingUppercase++;
        if (leadingUppercase <= 1) return char.ToLowerInvariant(value[0]) + value[1..];
        int acronymLength = leadingUppercase == value.Length ? leadingUppercase : leadingUppercase - 1;
        return value[..acronymLength].ToLowerInvariant() + value[acronymLength..];
    }

    private sealed class OrderedStringSet
    {
        private readonly HashSet<string> lookup = new(StringComparer.OrdinalIgnoreCase);
        private readonly List<string> values = new();
        public int Count => values.Count;
        public void Add(string value) { if (lookup.Add(value)) values.Add(value); }
        public List<string> ToList() => new(values);
    }
}
