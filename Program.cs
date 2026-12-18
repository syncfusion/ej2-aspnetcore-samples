using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.FileProviders;
using Syncfusion.EJ2;
using Syncfusion.Licensing;
using Syncfusion.Telemetry;
#region Schedule Usings
using EJ2ScheduleSample.Pages;
#endregion

#region AI Usings
using OpenAI;
using Syncfusion.EJ2.AI;
using Microsoft.Extensions.AI;
using EJ2CoreSampleBrowser.Services;
using System.ClientModel;
using System.ClientModel.Primitives;
#endregion

#region Diagram Usings
using StackExchange.Redis;
#endregion

using System.Text.RegularExpressions;

if (File.Exists(Directory.GetCurrentDirectory() + "/SyncfusionLicense.txt"))
{
    string licenseKey = File.ReadAllText(Directory.GetCurrentDirectory() + "/SyncfusionLicense.txt").Trim();
    SyncfusionLicenseProvider.RegisterLicense(licenseKey);
    if (File.Exists(Directory.GetCurrentDirectory() + "/wwwroot/scripts/index.js"))
    {
        string regexPattern = "ej.base.registerLicense(.*);";
        string jsContent = File.ReadAllText(Directory.GetCurrentDirectory() + "/wwwroot/scripts/index.js");
        MatchCollection matchCases = Regex.Matches(jsContent, regexPattern);
        foreach (Match matchCase in matchCases)
        {
            var replaceableString = matchCase.ToString();
            jsContent = jsContent.Replace(replaceableString, "ej.base.registerLicense('" + licenseKey + "');");
        }
        File.WriteAllText(Directory.GetCurrentDirectory() + "/wwwroot/scripts/index.js", jsContent);
    }
}

Telemetry.Disable();
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRouting(options => options.LowercaseUrls = true);
// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddHsts(options =>
{
    options.MaxAge = TimeSpan.FromDays(730);   // Set max-age to 730 days
    options.IncludeSubDomains = true;           // Include subdomains
    options.Preload = true;                     // Enable preload
});
builder.Services.AddRazorPages();
#region AI Configuration

/* Cloudflare AI Gateway + BYOK (OpenAI key is stored in Cloudflare, not in this app) */
// Account / gateway ids are not secrets. The gateway token and BYOK alias should come from env vars / config.
string cfAccountId = Environment.GetEnvironmentVariable("AI_ACCOUNT_ID") ?? "Replace your account ID";
string cfGatewayId = Environment.GetEnvironmentVariable("AI_GATEWAY_ID") ?? "Replace your gateway ID";
// Sent in the "cf-aig-authorization: Bearer ..." header.
string cfGatewayToken = Environment.GetEnvironmentVariable("AI_API_TOKEN") ?? "Replace your API token";
// Sent in the "cf-aig-byok-alias" header.
string cfByokAlias = Environment.GetEnvironmentVariable("AI_BYOK_ALIAS") ?? "Replace your BYOK alias";
string cfModel = "gpt-4.1-mini";
// The OpenAI SDK appends "/chat/completions" itself, so the endpoint stops at "/openai".
string cfEndpoint = $"https://gateway.ai.cloudflare.com/v1/{cfAccountId}/{cfGatewayId}/openai";

var cfClientOptions = new OpenAIClientOptions
{
    Endpoint = new Uri(cfEndpoint)
};
cfClientOptions.AddPolicy(
    new CloudflareGatewayPolicy(cfGatewayToken, cfByokAlias),
    PipelinePosition.BeforeTransport);

// The SDK requires a credential object; the value is never sent because the policy strips the Authorization header.
OpenAIClient openAIClient = new OpenAIClient(new ApiKeyCredential("byok-placeholder"), cfClientOptions);
IChatClient AIChatClient = openAIClient.GetChatClient(cfModel).AsIChatClient();

builder.Services.AddChatClient(AIChatClient);
builder.Services.AddScoped<UserTokenService>();
builder.Services.AddScoped<IChatInferenceService, AIService>(sp =>
{
    var userTokenService = sp.GetRequiredService<UserTokenService>();
    return new AIService(userTokenService, AIChatClient, openAIClient);
});
builder.Services.AddScoped<AIService>();
builder.Services.AddSyncfusionSmartComponents();
#endregion

builder.Services.AddMvc()
    .AddNewtonsoftJson(x =>
    {
        x.SerializerSettings.ContractResolver = null;
    });

#region Schedule Configuration

builder.Services.AddSignalR(options =>
{
    options.EnableDetailedErrors = true;
    options.MaximumReceiveMessageSize = 10 * 1024 * 1024;
    options.MaximumParallelInvocationsPerClient = 2;
    options.HandshakeTimeout = TimeSpan.FromMinutes(1);
});

#endregion

#region Diagram Configuration

builder.Services.AddSignalR(options =>
{
    options.EnableDetailedErrors = true;
    options.MaximumReceiveMessageSize = 10 * 1024 * 1024;
    options.MaximumParallelInvocationsPerClient = 2;
    options.HandshakeTimeout = TimeSpan.FromMinutes(1);
})
.AddJsonProtocol(options =>
{
    options.PayloadSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    options.PayloadSerializerOptions.WriteIndented = false;
    options.PayloadSerializerOptions.MaxDepth = 64;
    options.PayloadSerializerOptions.DefaultIgnoreCondition =
        System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
});

// Redis Connection
builder.Services.AddSingleton<IConnectionMultiplexer>(provider =>
{
    var connectionString = builder.Configuration.GetConnectionString("Redis")
        ?? "localhost:6379,abortConnect=false";
    return ConnectionMultiplexer.Connect(connectionString);
});
#endregion

builder.Services.AddDirectoryBrowser();
builder.Services.AddRazorPages().AddRazorRuntimeCompilation();
builder.Services.AddControllersWithViews().AddRazorRuntimeCompilation(); 
builder.Services.AddAntiforgery(o => o.HeaderName = "XSRF-TOKEN");
#if REDIS
builder.Services.AddMemoryCache();
builder.Services.AddDistributedRedisCache(option => { option.Configuration = builder.Configuration["ConnectionStrings:Redis"]; });
#endif



// CORS policy for Blazor client and Azure-hosted URLs (used by SignalR)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazorClient", policy =>
    {
        policy.WithOrigins(
            "https://blazor.syncfusion.com/",
            "https://sfblazor.azurewebsites.net/"
        )
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials();
    });
});

builder.Services.Configure<CookiePolicyOptions>(options =>
{
    options.MinimumSameSitePolicy = SameSiteMode.Strict;
});
var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseCookiePolicy(new CookiePolicyOptions
{
    HttpOnly = Microsoft.AspNetCore.CookiePolicy.HttpOnlyPolicy.Always,  // Always make cookies HttpOnly
    Secure = Microsoft.AspNetCore.Http.CookieSecurePolicy.Always,
    MinimumSameSitePolicy = SameSiteMode.Strict  // SameSiteStrict to prevent cross-site requests
});

app.UseRouting();

// De-index direct browser hits to the Azure URLs. When AWS CloudFront proxies
var noIndexHosts = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
{
    "ej2aspnetcore-prod.azurewebsites.net",
    "ej2aspnetcore-prod-staging.azurewebsites.net"
};

app.Use(async (context, next) =>
{
    var host = context.Request.Host.Host;
    var forwardedHost = context.Request.Headers["X-Forwarded-Host"].ToString();
    var amzCfId = context.Request.Headers["X-Amz-Cf-Id"].ToString();

    bool isAwsProxied =
        forwardedHost.Equals("ej2.syncfusion.com", StringComparison.OrdinalIgnoreCase) ||
        !string.IsNullOrEmpty(amzCfId);

    if (!isAwsProxied && noIndexHosts.Contains(host))
    {
        context.Response.Headers["X-Robots-Tag"] = "noindex, nofollow";
    }

    await next();
});

// Important for SignalR WebSocket upgrade when hosting client separately
app.UseCors("AllowBlazorClient");
app.UseAuthorization();
app.MapControllerRoute(name: "default",
    pattern: "{controller}/{action}");
app.MapRazorPages();

app.UseFileServer();
app.UseStaticFiles(new StaticFileOptions
{
    ServeUnknownFileTypes = true,
    DefaultContentType = "plain/text",
    FileProvider = new PhysicalFileProvider(
    Path.Combine(Directory.GetCurrentDirectory(), "Pages")),
    RequestPath = "/Pages"
});

app.UseStaticFiles(new StaticFileOptions
{
    ServeUnknownFileTypes = true,
    DefaultContentType = "plain/text",
    FileProvider = new PhysicalFileProvider(
        Path.Combine(Directory.GetCurrentDirectory(), "Models")),
    RequestPath = "/Models"
});

app.UseStaticFiles(new StaticFileOptions
{
    ServeUnknownFileTypes = true,
    DefaultContentType = "plain/text",
    FileProvider = new PhysicalFileProvider(
        Path.Combine(Directory.GetCurrentDirectory(), "Controllers")),
    RequestPath = "/Controllers"
});
app.UseStaticFiles(new StaticFileOptions
{
    ServeUnknownFileTypes = true,
    DefaultContentType = "plain/text",
    FileProvider = new PhysicalFileProvider(
        Path.Combine(Directory.GetCurrentDirectory(), "Views")),
    RequestPath = "/Views"
});

#region Schedule Hub Configuration
app.UseEndpoints(endpoints =>
{
    endpoints.MapHub<ScheduleHub>("/scheduleHub");
});
#endregion

app.Run();

