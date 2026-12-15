using global::BasisTheory.Client;
using global::BasisTheory.Client.Core;

namespace BasisTheory.Client.ApplePay;

public partial interface IMerchantClient
{
    public global::BasisTheory.Client.ApplePay.Merchant.ICertificatesClient Certificates { get; }
    WithRawResponseTask<ApplePayMerchant> GetAsync(
        string id,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<ApplePayMerchant> DeleteAsync(
        string id,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    Task<Pager<ApplePayMerchant>> ListAsync(
        MerchantListRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<ApplePayMerchant> CreateAsync(
        ApplePayMerchantRegisterRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
