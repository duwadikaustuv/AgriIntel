using Polly;
using Polly.Extensions.Http;
using System;
using System.Net.Http;

namespace AgriIntel.Infrastructure.Policies;

public static class RetryPolicies
{
    public static IAsyncPolicy<HttpResponseMessage> GetGovernmentApiRetryPolicy()
    {
        return HttpPolicyExtensions
            .HandleTransientHttpError()
            .OrResult(msg => msg.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
            .OrResult(msg => msg.StatusCode == System.Net.HttpStatusCode.ServiceUnavailable)
            .OrResult(msg => msg.StatusCode == System.Net.HttpStatusCode.GatewayTimeout)
            .WaitAndRetryAsync(
                3,
                retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt)),
                onRetry: (outcome, timespan, retryAttempt, context) =>
                {
                    var statusCode = outcome.Result?.StatusCode.ToString() ?? "Unknown";
                    Console.WriteLine($"[Polly] Government API retry {retryAttempt} after {timespan.TotalSeconds}s due to {statusCode}");
                }
            );
    }

    public static IAsyncPolicy<HttpResponseMessage> GetDefaultRetryPolicy()
    {
        return HttpPolicyExtensions
            .HandleTransientHttpError()
            .WaitAndRetryAsync(
                3,
                retryAttempt => TimeSpan.FromSeconds(Math.Pow(2, retryAttempt))
            );
    }
}