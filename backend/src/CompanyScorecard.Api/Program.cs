using CompanyScorecard.Identity;
using CompanyScorecard.Scorecard;
using CompanyScorecard.SharedKernel;

namespace CompanyScorecard.Api;

internal static class Program
{
    private static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.AddSingleton<ICurrentOrganization, ConfiguredOrganization>();
        builder.Services.AddIdentityModule(
            builder.Configuration.GetConnectionString("App")
            ?? throw new InvalidOperationException("ConnectionStrings:App is not set; see .env.example."));
        builder.Services.AddScorecardModule();

        // Every error is ProblemDetails with a fixed code and no internals (docs/conventions.md, Error handling).
        builder.Services.AddProblemDetails(options => options.CustomizeProblemDetails = context =>
            context.ProblemDetails.Extensions.TryAdd(
                "code", context.ProblemDetails.Status >= StatusCodes.Status500InternalServerError ? "unexpected_error" : "request_error"));

        var app = builder.Build();

        app.UseExceptionHandler();
        app.UseStatusCodePages();
        app.MapScorecard();

        await app.RunAsync();
    }
}
