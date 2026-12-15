using global::BasisTheory.Client;

namespace BasisTheory.Client.ApplePay;

public partial interface ISessionClient
{
    WithRawResponseTask<object> CreateAsync(
        ApplePaySessionRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
