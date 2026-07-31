using System.Net.Http.Json;
using VertexPay.Modules.Payments.Application.Models.Paystack;

namespace VertexPay.Modules.Payments.Infrastructure.Gateways.Paystack;

internal sealed class PaystackHttpClient(HttpClient httpClient)
{
    public async Task<PaystackInitilalizeResponse> InitializeAsync(PaystackInitializeRequest request, CancellationToken cancelToken)
    {
        using HttpResponseMessage response = await httpClient.PostAsJsonAsync("transaction/initialize", request, cancelToken);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<PaystackInitilalizeResponse>(cancellationToken: cancelToken))!;
    }

    public async Task<PaystackVerifyResponse> VerifyAsync(string reference, CancellationToken cancelToken)
    {
        using HttpResponseMessage response = await httpClient.GetAsync($"transaction/verify/{reference}", cancelToken);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<PaystackVerifyResponse>(cancellationToken: cancelToken))!;
    }
}
