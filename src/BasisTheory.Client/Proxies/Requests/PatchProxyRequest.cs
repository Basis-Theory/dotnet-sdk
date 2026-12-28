using global::BasisTheory.Client.Core;
using global::System.Text.Json.Serialization;

namespace BasisTheory.Client;

[Serializable]
public record PatchProxyRequest
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("destination_url")]
    public string? DestinationUrl { get; set; }

    [JsonPropertyName("request_transform")]
    public ProxyTransform? RequestTransform { get; set; }

    [JsonPropertyName("response_transform")]
    public ProxyTransform? ResponseTransform { get; set; }

    [JsonPropertyName("request_transforms")]
    public IEnumerable<ProxyTransform>? RequestTransforms { get; set; }

    [JsonPropertyName("response_transforms")]
    public IEnumerable<ProxyTransform>? ResponseTransforms { get; set; }

    [JsonPropertyName("application")]
    public Application? Application { get; set; }

    [JsonPropertyName("configuration")]
    public Dictionary<string, string>? Configuration { get; set; }

    [JsonPropertyName("require_auth")]
    public bool? RequireAuth { get; set; }

    [JsonPropertyName("unauthenticated_ip_allowlist")]
    public IEnumerable<IpAllowlistEntry>? UnauthenticatedIpAllowlist { get; set; }

    /// <summary>
    /// When true, expressions in the request body and request headers are forwarded as literal text. When omitted, a Proxy that changes to require_auth false gets true; otherwise the current value is kept.
    /// </summary>
    [JsonPropertyName("disable_detokenization")]
    public bool? DisableDetokenization { get; set; }

    /// <inheritdoc />
    public override string ToString()
    {
        return JsonUtils.Serialize(this);
    }
}
