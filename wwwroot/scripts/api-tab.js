'use strict';

var fs = require('fs');
var path = require('path');
var http = require('http');
var zlib = require('zlib');
var childProcess = require('child_process');

// Confirmed EJ2 component-to-package aliases used for Method metadata lookup.
var packageComponents = {
    'ej2-barcode-generator': ['BarcodeGenerator', 'DataMatrixGenerator', 'QRCodeGenerator'],
    'ej2-blockeditor': ['BlockEditor'],
    'ej2-buttons': ['Button', 'CheckBox', 'ChipList', 'Fab', 'RadioButton', 'SpeedDial', 'Switch'],
    'ej2-calendars': ['Calendar', 'DatePicker', 'DateRangePicker', 'DateTimePicker', 'TimePicker'],
    'ej2-charts': ['Chart', 'Chart3D', 'CircularChart3D', 'AccumulationChart', 'BulletChart', 'RangeNavigator', 'Sankey', 'Smithchart', 'Sparkline', 'StockChart'],
    'ej2-circulargauge': ['CircularGauge'],
    'ej2-diagrams': ['Diagram', 'Overview', 'SymbolPalette'],
    'ej2-dropdowns': ['AutoComplete', 'ComboBox', 'DropDownList', 'DropDownTree', 'ListBox', 'Mention', 'MultiColumnComboBox', 'MultiSelect'],
    'ej2-filemanager': ['FileManager'], 'ej2-form-builder': ['FormBuilder'],
    'ej2-form-renderer': ['FormRenderer'], 'ej2-gantt': ['Gantt'],
    'ej2-grids': ['Grid'], 'ej2-heatmap': ['HeatMap'],
    'ej2-inputs': ['ColorPicker', 'MaskedTextBox', 'NumericTextBox', 'Rating', 'Signature', 'Slider', 'TextArea', 'TextBox', 'Uploader'],
    'ej2-kanban': ['Kanban'], 'ej2-lineargauge': ['LinearGauge'],
    'ej2-lists': ['ListView'], 'ej2-maps': ['Maps'],
    'ej2-navigations': ['Accordion', 'AppBar', 'Breadcrumb', 'Carousel', 'ContextMenu', 'Menu', 'Sidebar', 'Tab', 'Toolbar', 'TreeView'],
    'ej2-popups': ['Dialog', 'Popup', 'Spinner', 'Tooltip'],
    'ej2-progressbar': ['ProgressBar'], 'ej2-richtexteditor': ['RichTextEditor'],
    'ej2-schedule': ['RecurrenceEditor', 'Schedule'],
    'ej2-splitbuttons': ['DropDownButton', 'ProgressButton', 'SplitButton'],
    'ej2-treegrid': ['TreeGrid'], 'ej2-treemap': ['TreeMap']
};

var knownComponentPackages = {};
Object.keys(packageComponents).forEach(function (packageName) {
    packageComponents[packageName].forEach(function (componentName) {
        knownComponentPackages[componentName] = packageName;
    });
});

var ej2ApiPackages = Object.keys(packageComponents).concat([
    'ej2-base', 'ej2-headless-editor', 'ej2-richtexteditor-ui', 'ej2-workflow-designer'
]);

function normalize(value) { return String(value || '').replace(/[^A-Za-z0-9]/g, '').toLowerCase(); }

function runDotnet(args, cwd, message) {
    var result = childProcess.spawnSync('dotnet', args, { cwd: cwd, stdio: 'inherit', shell: false });
    if (result.error) throw result.error;
    if (result.status !== 0) throw new Error(message + ' Exit code: ' + result.status + '.');
}

function getMetadataBaseUrl() {
    return 'http://npmci.syncfusion.com.s3-website.ap-south-1.amazonaws.com/development/api/';
}

function getDocumentationBaseUrl() { return 'https://ej2.syncfusion.com/documentation/api/'; }
function downloadJson(url) {
    return new Promise(function (resolve, reject) {
        http.get(url, function (response) {
            if (response.statusCode !== 200) {
                response.resume();
                reject(new Error('HTTP ' + response.statusCode + ' while downloading ' + url));
                return;
            }
            var encoding = String(response.headers['content-encoding'] || '').toLowerCase();
            var stream = encoding.indexOf('gzip') >= 0 ? response.pipe(zlib.createGunzip()) : response;
            var chunks = [];
            stream.on('data', function (chunk) { chunks.push(Buffer.from(chunk)); });
            stream.on('end', function () {
                try { resolve(JSON.parse(Buffer.concat(chunks).toString('utf8'))); }
                catch (error) { reject(new Error('Invalid JSON from ' + url + ': ' + error.message)); }
            });
            stream.on('error', reject);
        }).on('error', reject);
    });
}
function commentText(node) {
    var comment = node && node.comment;
    return comment ? [comment.shortText || '', comment.text || ''].filter(Boolean).join(' ').replace(/\s+/g, ' ').trim() : '';
}
function escapeHtml(value) {
    return String(value || '').replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;')
        .replace(/"/g, '&quot;').replace(/'/g, '&#39;');
}
function toHtml(text) {
    if (!text) return '';
    var encoded = escapeHtml(text);
    encoded = encoded.replace(/\[([^\]]+)\]\((https?:\/\/[^\s)]+)\)/g, function (_, label, url) {
        return '<a href="' + url + '" target="_blank" rel="noopener noreferrer">' + label + '</a>';
    });
    return '<p>' + encoded.replace(/`([^`]+)`/g, '<code>$1</code>') + '</p>';
}
function walkTypeDoc(node, packageName, catalog, classPackageMap) {
    if (!node || typeof node !== 'object') return;
    if (node.kindString === 'Class' && node.name && node.flags &&
        (node.flags.isExported || node.flags.isPublic) && !node.flags.isPrivate) {
        var className = String(node.name).replace(/"/g, '');
        catalog[className] = catalog[className] || { events: {}, methods: {} };
        classPackageMap[className] = classPackageMap[className] || packageName;
        (node.children || []).forEach(function (member) {
            var flags = member.flags || {};
            if (flags.isPrivate || flags.isProtected || !(flags.isPublic || flags.isExported)) return;
            if (member.kindString !== 'Event' && member.kindString !== 'Method') return;
            var category = member.kindString === 'Event' ? 'events' : 'methods';
            var description = member.kindString === 'Method' && member.signatures && member.signatures.length
                ? commentText(member.signatures[0]) : commentText(member);
            catalog[className][category][member.name] = {
                name: member.name, type: member.kindString, description: toHtml(description),
                link: getDocumentationBaseUrl() + className.toLowerCase() + '/#' + String(member.name).toLowerCase()
            };
        });
    }
    (node.children || []).forEach(function (child) { walkTypeDoc(child, packageName, catalog, classPackageMap); });
}
async function loadPackageMetadata(packageName, catalog, classPackageMap, loadedPackages) {
    if (loadedPackages.has(packageName) || ej2ApiPackages.indexOf(packageName) === -1) return;
    var json = await downloadJson(getMetadataBaseUrl() + packageName + '/file.json');
    walkTypeDoc(json, packageName, catalog, classPackageMap);
    loadedPackages.add(packageName);
}
function walk(directory, callback) {
    fs.readdirSync(directory, { withFileTypes: true }).forEach(function (entry) {
        var item = path.join(directory, entry.name);
        entry.isDirectory() ? walk(item, callback) : callback(item);
    });
}
// Find direct client-side Method calls made through an EJ2 component instance.
function scanMethodUsage(pagesDirectory) {
    var usage = {};
    walk(pagesDirectory, function (file) {
        if (!/\.cshtml$/i.test(file)) return;
        var source = fs.readFileSync(file, 'utf8');
        var route = path.relative(pagesDirectory, file).replace(/\\/g, '/').replace(/\.cshtml$/i, '').toLowerCase();
        var ids = {}, variables = {}, match;
        var root = /<ejs-([a-z0-9-]+)\b[\s\S]*?\bid\s*=\s*["']([^"']+)["'][\s\S]*?>/gi;
        while ((match = root.exec(source))) ids[match[2]] = match[1];
        var instance = /(?:var|let|const)\s+([A-Za-z_$][\w$]*)\s*=\s*document\.getElementById\(\s*["']([^"']+)["']\s*\)\.ej2_instances\s*\[\s*0\s*\]/g;
        while ((match = instance.exec(source))) if (ids[match[2]]) variables[match[1]] = ids[match[2]];
        Object.keys(variables).forEach(function (variable) {
            var calls = new RegExp('\\b' + variable.replace(/[$]/g, '\\$&') + '\\.([A-Za-z_$][\\w$]*)\\s*\\(', 'g');
            var call;
            while ((call = calls.exec(source))) {
                usage[route] = usage[route] || [];
                var key = variables[variable] + '.' + call[1];
                if (!usage[route].some(function (item) { return item.key === key; })) {
                    usage[route].push({ key: key, rawComponent: variables[variable], method: call[1] });
                }
            }
        });
    });
    return usage;
}
function findCatalogClass(rawName, catalog) {
    return Object.keys(catalog).find(function (name) { return normalize(name) === normalize(rawName); }) || null;
}
function collectMethodComponents(usage) {
    var components = new Set();
    Object.keys(usage).forEach(function (route) {
        usage[route].forEach(function (item) { components.add(item.rawComponent); });
    });
    return Array.from(components);
}
// Load TypeDoc metadata only for packages required by the detected Method calls.
async function buildJavaScriptCatalog(usage) {
    var catalog = {}, classPackageMap = {}, loadedPackages = new Set();
    var components = collectMethodComponents(usage), initialPackages = new Set();
    components.forEach(function (componentName) {
        var mappedName = Object.keys(knownComponentPackages).find(function (name) {
            return normalize(name) === normalize(componentName);
        });
        if (mappedName) initialPackages.add(knownComponentPackages[mappedName]);
    });
    var packages = Array.from(initialPackages);
    for (var i = 0; i < packages.length; i++) {
        await loadPackageMetadata(packages[i], catalog, classPackageMap, loadedPackages);
    }
    var unresolved = components.filter(function (name) { return !findCatalogClass(name, catalog); });
    for (var p = 0; unresolved.length && p < ej2ApiPackages.length; p++) {
        await loadPackageMetadata(ej2ApiPackages[p], catalog, classPackageMap, loadedPackages);
        unresolved = unresolved.filter(function (name) { return !findCatalogClass(name, catalog); });
    }
    return catalog;
}
// Add validated JavaScript Methods to the API/Event map produced by the C# tool.
function mergeJavaScriptMetadata(resolvedMap, usage, catalog) {
    Object.keys(resolvedMap).forEach(function (route) {
        var normalized = {};
        Object.keys(resolvedMap[route]).forEach(function (component) {
            var className = findCatalogClass(component, catalog) || component;
            var entry = resolvedMap[route][component];
            entry.properties = entry.properties || []; entry.events = entry.events || []; entry.methods = entry.methods || [];
            var eventCatalog = catalog[className] ? catalog[className].events : {};
            entry.properties = entry.properties.filter(function (name) {
                var eventName = Object.keys(eventCatalog).find(function (candidate) { return normalize(candidate) === normalize(name); });
                if (eventName && entry.events.indexOf(eventName) < 0) entry.events.push(eventName);
                return !eventName;
            });
            normalized[className] = entry;
        });
        resolvedMap[route] = normalized;
    });
    Object.keys(usage).forEach(function (route) {
        usage[route].forEach(function (item) {
            var className = findCatalogClass(item.rawComponent, catalog);
            if (!className || !catalog[className]) return;
            var methodName = Object.keys(catalog[className].methods).find(function (name) {
                return normalize(name) === normalize(item.method);
            });
            if (!methodName) return;
            resolvedMap[route] = resolvedMap[route] || {};
            resolvedMap[route][className] = resolvedMap[route][className] || { properties: [], events: [], methods: [] };
            if (resolvedMap[route][className].methods.indexOf(methodName) < 0) resolvedMap[route][className].methods.push(methodName);
        });
    });
    return resolvedMap;
}
// Build the final route-wise API, Events, and Methods structure.
function buildApiList(resolvedMap, apiTable, jsCatalog) {
    var result = {};
    Object.keys(resolvedMap).forEach(function (route) {
        var routeData = {};
        Object.keys(resolvedMap[route] || {}).forEach(function (className) {
            var source = resolvedMap[route][className];
            var target = { properties: [], events: [], methods: [] };
            ['properties', 'events'].forEach(function (category) {
                (source[category] || []).forEach(function (name) {
                    if (apiTable[className] && apiTable[className][name]) target[category].push(apiTable[className][name]);
                });
            });
            (source.methods || []).forEach(function (name) {
                if (jsCatalog[className] && jsCatalog[className].methods[name]) target.methods.push(jsCatalog[className].methods[name]);
            });
            if (target.properties.length || target.events.length || target.methods.length) routeData[className] = target;
        });
        if (Object.keys(routeData).length) result[route] = routeData;
    });
    return result;
}
function writeJavaScriptVariable(file, variable, value, beautify) {
    fs.writeFileSync(file,
        'if (typeof window === "undefined") {\n    var window = exports.window = {};\n}\n\nwindow.' + variable + ' = ' +
        beautify(value, null, 2, 100) + ';\n', 'utf8');
}
async function generateApi(options) {
    var root = options.projectRoot || process.cwd();
    var dataDirectory = path.resolve(root, options.apiDataDirectory);
    var assetsFile = path.resolve(root, options.projectAssetsPath);
    var resolvedFile = path.join(dataDirectory, 'resolved-sample-api-map.json');
    var tableFile = path.join(dataDirectory, 'api-table.json');
    fs.mkdirSync(dataDirectory, { recursive: true });

    // project.assets.json contains the NuGet package graph restored for the main
    // sample-browser project. Restore only when that file is unavailable.
    if (!fs.existsSync(assetsFile)) {
        runDotnet(
            ['restore', options.apiSourceProject],
            root,
            'Main project restore failed.'
        );
    }

    // Run the standalone console generator. This command scans Razor samples and
    // inspects Syncfusion ASP.NET Core DLL/XML metadata. It does not start Kestrel
    // or the main web application.
    runDotnet([
        'run',
        '--project', options.apiGeneratorProject,
        '--configuration', 'Release',
        '--',
        'build',
        path.resolve(root, options.pagesDirectory),
        assetsFile,
        resolvedFile,
        tableFile
    ], root, 'API metadata generation failed.');

    // SampleApiProcessor.cs writes sample-wise API and Event member names.
    var resolvedMap = JSON.parse(
        fs.readFileSync(resolvedFile, 'utf8').replace(/^\uFEFF/, '')
    );

    // Scan JavaScript in the Razor files for direct EJ2 instance method calls,
    // then validate those methods against the required TypeDoc file.json catalogs.
    var methodUsage = scanMethodUsage(path.resolve(root, options.pagesDirectory));
    var jsCatalog = await buildJavaScriptCatalog(methodUsage);
    mergeJavaScriptMetadata(resolvedMap, methodUsage, jsCatalog);

    // ApiMetadataProcessor.cs writes type, description, and documentation links
    // for the resolved API properties and Events.
    var apiTable = JSON.parse(
        fs.readFileSync(tableFile, 'utf8').replace(/^\uFEFF/, '')
    );

    // Merge route usage, API/Event metadata, and Method metadata into api-list.js.
    // samplelist.js remains owned by generate-searchlist; api-request.json is unused.
    writeJavaScriptVariable(
        path.resolve(root, options.apiListOutputPath),
        'apiList',
        buildApiList(resolvedMap, apiTable, jsCatalog),
        options.beautify
    );
}
module.exports = { generateApi: generateApi };
