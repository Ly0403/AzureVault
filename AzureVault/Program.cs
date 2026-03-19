using Azure;
using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.AddAzureKeyVault(
    new Uri(builder.Configuration["VaultUri"]!), 
    new DefaultAzureCredential()
    );

builder.Services
    .AddOptions<VaultConfigurations>()
    .BindConfiguration("VaultConfigurations")
    .ValidateOnStart()
    .ValidateDataAnnotations();

var app = builder.Build();

app.MapGet("/", async (IConfiguration configuration) =>
{
    SecretClient client = new (new Uri(configuration["VaultUri"]!), new DefaultAzureCredential());

    Response<KeyVaultSecret> secret = await client.GetSecretAsync("test");

    return secret.Value;
});

app.MapGet("/v2", async (IConfiguration configuration) =>
{
    var secret = configuration["test"];

    return secret;
});

app.MapGet("/v3", async (IOptions<VaultConfigurations> vaultOptions) =>
{
    VaultConfigurations options = vaultOptions.Value;

    var secret = options.TestRequired;

    return secret;
});

app.Run();
