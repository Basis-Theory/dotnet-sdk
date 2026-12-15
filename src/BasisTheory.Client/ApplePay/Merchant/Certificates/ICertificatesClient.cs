using global::BasisTheory.Client;
using global::BasisTheory.Client.Core;

namespace BasisTheory.Client.ApplePay.Merchant;

public partial interface ICertificatesClient
{
    WithRawResponseTask<ApplePayMerchantCertificates> GetAsync(
        string merchantId,
        string id,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<ApplePayMerchantCertificates> DeleteAsync(
        string merchantId,
        string id,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    Task<Pager<ApplePayMerchantCertificates>> ListAsync(
        string merchantId,
        CertificatesListRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );

    WithRawResponseTask<ApplePayMerchantCertificates> CreateAsync(
        string merchantId,
        ApplePayMerchantCertificatesRegisterRequest request,
        RequestOptions? options = null,
        CancellationToken cancellationToken = default
    );
}
