namespace Inventory.Infrastructure.HttpClients;

/// <summary>Retries safe GET requests while the API is starting with its database.</summary>
public class ApiStartupRetryHandler : DelegatingHandler
{
    private const int MaximumAttempts = 20;
    private static readonly TimeSpan RetryDelay = TimeSpan.FromMilliseconds(750);

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        if (request.Method != HttpMethod.Get)
        {
            return await base.SendAsync(request, cancellationToken);
        }

        for (var attempt = 1; attempt <= MaximumAttempts; attempt++)
        {
            try
            {
                var response = await base.SendAsync(request, cancellationToken);
                var apiIsStarting = response.StatusCode == System.Net.HttpStatusCode.ServiceUnavailable;

                if (!apiIsStarting || attempt == MaximumAttempts)
                {
                    return response;
                }

                response.Dispose();
            }
            catch (HttpRequestException) when (attempt < MaximumAttempts)
            {
                // The API process has not opened its port yet.
            }

            await Task.Delay(RetryDelay, cancellationToken);
        }

        throw new HttpRequestException("Inventory.API did not become ready in time.");
    }
}
