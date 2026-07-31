using System.Net.Http.Json;
using VertexPay.Modules.Payments.Application.Models.Flutterwave;

namespace VertexPay.Modules.Payments.Infrastructure.Gateways.Flutterwave;

public sealed class FlutterwaveHttpClient(HttpClient httpClient)
{
    public async Task<FlutterwaveInitializeResponse> InitializePaymentAsync(FlutterwaveInitializeRequest request, CancellationToken cancelToken)
    {
        using HttpResponseMessage response = await httpClient.PostAsJsonAsync("payments", request, cancelToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<FlutterwaveInitializeResponse>(cancellationToken: cancelToken);

    }
}
