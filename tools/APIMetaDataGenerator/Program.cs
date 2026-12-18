using System;
using System.Collections.Generic;

// Standalone build-time entry point used by gulp build-api-list.
if (args.Length != 5 ||
    !args[0].Equals("build", StringComparison.OrdinalIgnoreCase))
{
    Console.Error.WriteLine(
        "Usage:" + Environment.NewLine +
        "  ApiMetadataGenerator build " +
        "<samples-directory> <project.assets.json> " +
        "<resolved-sample-api-map.json> <api-table.json>");
    return 1;
}

try
{
    // Scan Razor samples and collect raw Syncfusion API/Event candidates.
    Dictionary<string, Dictionary<string, string[]>> rawMap =
        CshtmlApiExtractor.ExtractDirectory(args[1]);

    // Load restored Syncfusion DLL/XML metadata once and reuse the catalog.
    ApiAssemblyCatalog catalog = ApiAssemblyCatalog.Load(args[2]);

    // Resolve valid members and categorize them as Properties or Events.
    Dictionary<string, Dictionary<string, CategorizedApiMembers>> resolvedMap =
        ApiNameResolver.Resolve(rawMap, catalog);

    // Write sample route-wise member names.
    ApiNameResolver.Write(args[3], resolvedMap);

    // Write type, description, and documentation-link metadata.
    ApiMetadataProcessor.GenerateResolved(resolvedMap, catalog, args[4]);
    return 0;
}
catch (Exception exception)
{
    Console.Error.WriteLine("[API] Metadata generation failed: " + exception.Message);
    return 1;
}
