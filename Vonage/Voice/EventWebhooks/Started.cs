#region
using System.Text.Json.Serialization;
using Newtonsoft.Json;
#endregion

namespace Vonage.Voice.EventWebhooks;

/// <summary>
///     Webhook event received when a call has been created and started.
/// </summary>
public class Started : CallStatusEvent
{
    /// <summary>
    ///     The number of calls per second (CPS) currently in use in the region. Only present when the call was created with
    ///     return_cps_on_started set to true.
    /// </summary>
    [JsonProperty("cps_region_usage")]
    [JsonPropertyName("cps_region_usage")]
    public int? CpsRegionUsage { get; set; }

    /// <summary>
    ///     The number of calls per second (CPS) currently in use globally. Only present when the call was created with
    ///     return_cps_on_started set to true.
    /// </summary>
    [JsonProperty("cps_global_usage")]
    [JsonPropertyName("cps_global_usage")]
    public int? CpsGlobalUsage { get; set; }

    /// <summary>
    ///     The calls per second (CPS) limit for the account. Only present when the call was created with
    ///     return_cps_on_started set to true.
    /// </summary>
    [JsonProperty("cps_limit")]
    [JsonPropertyName("cps_limit")]
    public int? CpsLimit { get; set; }
}