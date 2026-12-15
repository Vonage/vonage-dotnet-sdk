#region
using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Vonage.Common.Exceptions;
#endregion

namespace Vonage.Voice;

/// <summary>
///     Represents the properties for Advanced Machine Detection.
/// </summary>
public record AdvancedMachineDetectionProperties
{
    /// <summary>
    ///     Represents the behavior for AdvancedMachineDetection.
    /// </summary>
    public enum MachineDetectionBehavior
    {
        /// <summary>
        ///     Indicates the call will continue even if a machine is detected.
        /// </summary>
        [EnumMember(Value = "continue")] Continue,

        /// <summary>
        ///     Indicates the call will be terminated if a machine is detected.
        /// </summary>
        [EnumMember(Value = "hangup")] Hangup,
    }

    /// <summary>
    ///     Represents the mode for AdvancedMachineDetection.
    /// </summary>
    public enum MachineDetectionMode
    {
        /// <summary>
        ///     Indicates the system detects if a machine answered and send a status in the webhook payload.
        /// </summary>
        [EnumMember(Value = "detect")] Detect,

        /// <summary>
        ///     Indicates the system also attempts to detect voice mail beep and sends an additional parameter sub_state in the
        ///     webhook with the value beep_start.
        /// </summary>
        [EnumMember(Value = "detect_beep")] DetectBeep,

        /// <summary>
        ///     Indicates the system detects if a machine answered, and an NCCO returned from the machine detection webhook
        ///     interrupts the current NCCO. Required to navigate call screeners.
        /// </summary>
        [EnumMember(Value = "default")] Default,
    }

    /// <summary>
    ///     Constructor for AdvancedMachineDetectionProperties.
    /// </summary>
    /// <param name="behavior">
    ///     When hangup is used, the call will be terminated if a machine is detected. When continue is
    ///     used, the call will continue even if a machine is detected.
    /// </param>
    /// <param name="mode">
    ///     Detect if machine answered and sends a human or machine status in the webhook payload. When set to
    ///     detect_beep, the system also attempts to detect voice mail beep and sends an additional parameter sub_state in the
    ///     webhook with the value beep_start.
    /// </param>
    /// <param name="beepTimeout">
    ///     Maximum time in seconds Vonage should wait for a machine beep to be detected. A machine event
    ///     with sub_state set to beep_timeout will be sent if the timeout is exceeded.
    /// </param>
    /// <exception cref="VonageException">When Beep Timeout is lower than 45, or higher than 120.</exception>
    public AdvancedMachineDetectionProperties(MachineDetectionBehavior behavior, MachineDetectionMode mode,
        int beepTimeout) : this(behavior, mode, beepTimeout, false)
    {
    }

    /// <summary>
    ///     Constructor for AdvancedMachineDetectionProperties.
    /// </summary>
    /// <param name="behavior">
    ///     When hangup is used, the call will be terminated if a machine is detected. When continue is
    ///     used, the call will continue even if a machine is detected.
    /// </param>
    /// <param name="mode">
    ///     Detect if machine answered and sends a human or machine status in the webhook payload. When set to
    ///     detect_beep, the system also attempts to detect voice mail beep and sends an additional parameter sub_state in the
    ///     webhook with the value beep_start.
    /// </param>
    /// <param name="beepTimeout">
    ///     Maximum time in seconds Vonage should wait for a machine beep to be detected. A machine event
    ///     with sub_state set to beep_timeout will be sent if the timeout is exceeded.
    /// </param>
    /// <param name="callScreener">
    ///     Whether to navigate call screeners. Requires the Continue behavior and the Default mode.
    /// </param>
    /// <exception cref="VonageException">
    ///     When Beep Timeout is lower than 45, or higher than 120, or when Call Screener is enabled without the Continue
    ///     behavior and the Default mode.
    /// </exception>
    public AdvancedMachineDetectionProperties(MachineDetectionBehavior behavior, MachineDetectionMode mode,
        int beepTimeout, bool callScreener)
    {
        if (beepTimeout is < 45 or > 120)
        {
            throw new VonageException("Beep Timeout has a minimal value of 45, and a maximal value of 120.");
        }

        if (callScreener && !SupportsCallScreener(behavior, mode))
        {
            throw new VonageException("Call Screener requires the Continue behavior and the Default mode.");
        }

        this.Behavior = behavior;
        this.Mode = mode;
        this.BeepTimeout = beepTimeout;
        this.CallScreener = callScreener;
    }

    private static bool SupportsCallScreener(MachineDetectionBehavior behavior, MachineDetectionMode mode) =>
        behavior == MachineDetectionBehavior.Continue && mode == MachineDetectionMode.Default;

    /// <summary>
    ///     Maximum time in seconds Vonage should wait for a machine beep to be detected. A machine event
    ///     with sub_state set to beep_timeout will be sent if the timeout is exceeded.
    /// </summary>
    [JsonProperty("beep_timeout", Order = 2)]
    public int BeepTimeout { get; }

    /// <summary>
    ///     When hangup is used, the call will be terminated if a machine is detected. When continue is
    ///     used, the call will continue even if a machine is detected.
    /// </summary>
    [JsonProperty("behavior", Order = 0, DefaultValueHandling = DefaultValueHandling.Include)]
    [JsonConverter(typeof(StringEnumConverter))]
    public MachineDetectionBehavior Behavior { get; }

    /// <summary>
    ///     Detect if machine answered and sends a human or machine status in the webhook payload. When set to
    ///     detect_beep, the system also attempts to detect voice mail beep and sends an additional parameter sub_state in the
    ///     webhook with the value beep_start.
    /// </summary>
    [JsonProperty("mode", Order = 1, DefaultValueHandling = DefaultValueHandling.Include)]
    [JsonConverter(typeof(StringEnumConverter))]
    public MachineDetectionMode Mode { get; }

    /// <summary>
    ///     Whether to navigate call screeners. The machine detection webhook then reports the prompt_end or
    ///     prompt_end_timeout sub_state.
    /// </summary>
    [JsonProperty("call_screener", Order = 3)]
    public bool CallScreener { get; }
}