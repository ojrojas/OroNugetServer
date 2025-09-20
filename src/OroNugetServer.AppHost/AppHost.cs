using System.Runtime.InteropServices;
using Microsoft.Extensions.Configuration;
using OroNugetServer.AppHost;

var builder = DistributedApplication.CreateBuilder(args);
var configuration = builder.Configuration;

builder.AddForwardedHeaders();

// var ollama = builder.AddOllama("ollama");

// ollama.WithVolume("ollama-store", "/root/.ollama");
// if (!RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
// {
//     ollama
//         .WithGPUSupport()
//         // .WithOpenWebUI()
//         ;
// }

// var embeddings = ollama.AddModel("embedding", "all-minilm");

var Seq = "Seq";
var OroServerNugetApi = "OroServerNugetApi__Url";

var launchProfile = ShouldUseHttpForEndpoints(configuration) ? "http" : "https";

var postgres = builder.AddPostgres("postgres")
.WithImage("ankane/pgvector")
    .WithImageTag("latest").WithPgAdmin(action => action.WithImageTag("latest"));

var seq = builder.AddSeq(Seq);
var nugetDb = postgres.AddDatabase("nugetdb");
var oroNugetServerApi = builder.AddProject<Projects.OroNugetServer_Api>("server-nuget-api", launchProfile);


oroNugetServerApi.WithEnvironment(OroServerNugetApi, oroNugetServerApi.GetEndpoint(launchProfile));

builder.Build().Run();


static bool ShouldUseHttpForEndpoints(IConfiguration configuration)
{
    const string EnvVarName = "ORO_NUGETSERVER_USE_HTTP_ENDPOINTS";
    var envValue = configuration.GetSection(EnvVarName).Value;

    // Attempt to parse the environment variable value; return true if it's exactly "1".
    return int.TryParse(envValue, out int result) && result == 1;
}