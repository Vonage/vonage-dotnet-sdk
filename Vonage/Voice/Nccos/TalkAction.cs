#region
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
#endregion

namespace Vonage.Voice.Nccos;

/// <summary>
///     Represents an NCCO Talk action that plays a text-to-speech message to the caller.
/// </summary>
public class TalkAction : NccoAction
{
    /// <summary>
    ///     Defines the text-to-speech provider to use for speech synthesis.
    /// </summary>
    public enum TalkProvider
    {
        /// <summary>
        ///     ElevenLabs is not supported by the Voice API.
        /// </summary>
        [Obsolete("ElevenLabs is not supported by the Voice API.")]
        [EnumMember(Value = "ElevenLabs")]
        ElevenLabs,

        /// <summary>
        ///     Use Google Cloud Text-to-Speech as the text-to-speech provider.
        /// </summary>
        [EnumMember(Value = "google")] Google,

        /// <summary>
        ///     The Voice API does not accept "Polly". Use <see cref="Amazon" /> for Amazon Polly.
        /// </summary>
        [Obsolete("The Voice API does not accept \"Polly\". Use Amazon for Amazon Polly.")]
        [EnumMember(Value = "Polly")]
        Polly,

        /// <summary>
        ///     Use Amazon Polly as the text-to-speech provider.
        /// </summary>
        [EnumMember(Value = "amazon")] Amazon,

        /// <summary>
        ///     Use Deepgram Aura as the text-to-speech provider.
        /// </summary>
        [EnumMember(Value = "deepgram")] Deepgram,
    }

    /// <inheritdoc />
    [JsonProperty("action", Order = 0)] public override ActionType Action => ActionType.Talk;

    /// <summary>
    ///     Set to true so this action is terminated when the user presses a button on the keypad.
    ///     Use this feature to enable users to choose an option without having to listen to the whole message
    ///     in your Interactive Voice Response (IVR ). If you set bargeIn to true on one more Stream actions then
    ///     the next non-stream action in the NCCO stack must be an input action. The default value is false.
    ///     Once bargeIn is set to true it will stay true (even if bargeIn: false is set in a following action)
    ///     until an input action is encountered
    /// </summary>
    [JsonProperty("bargeIn", Order = 2)]
    public bool BargeIn { get; set; }

    /// <summary>
    ///     The language (<see href="https://tools.ietf.org/html/bcp47">BCP-47</see>format) for the message you are sending.
    ///     Default: en-US. Possible values are listed in the
    ///     <see href="https://developer.nexmo.com/voice/voice-api/guides/text-to-speech#supported-languages">
    ///         Text-To-Speech
    ///         guide
    ///     </see>
    ///     .
    /// </summary>
    [JsonProperty("language", Order = 6)]
    public string Language { get; set; }

    /// <summary>
    ///     The volume level that the speech is played. This can be any value between -1 to 1 with 0 being the default.
    /// </summary>
    [JsonProperty("level", Order = 4)]
    public string Level { get; set; }

    /// <summary>
    ///     The number of times text is repeated before the Call is closed. The default value is 1. Set to 0 to loop
    ///     infinitely.
    /// </summary>
    [JsonProperty("loop", Order = 3)]
    public string Loop { get; set; }

    /// <summary>
    ///     Set to true to use the premium version of the specified style if available, otherwise the standard version will be
    ///     used. The default value is false.
    /// </summary>
    [JsonProperty("premium", Order = 8)]
    public bool Premium { get; set; }

    /// <summary>
    ///     The vocal style (vocal range, tessitura and timbre). Default: 0. Possible values are listed in the
    ///     <see href="https://developer.nexmo.com/voice/voice-api/guides/text-to-speech#supported-languages">
    ///         Text-To-Speech
    ///         guide
    ///     </see>
    ///     .
    /// </summary>
    [JsonProperty("style", Order = 7)]
    public int? Style { get; set; }

    /// <summary>
    ///     A string of up to 1,500 characters (excluding SSML tags) containing the message to be
    ///     synthesized in the Call or Conversation. A single comma in text adds a short pause to the
    ///     synthesized speech. To add a longer pause a break tag needs to be used in SSML.
    ///     To use SSML tags, you must enclose the text in a speak element.
    /// </summary>
    [JsonProperty("text", Order = 1)]
    public string Text { get; set; }

    /// <summary>
    ///     The text-to-speech provider to use (Google, Amazon, or Deepgram). If not specified, the default Vonage TTS engine
    ///     is used. Requires provider options, and cannot be combined with <see cref="Premium" />, <see cref="Style" />, or a
    ///     <see cref="Language" /> other than en-US.
    /// </summary>
    [JsonProperty("provider", Order = 9)]
    [JsonConverter(typeof(StringEnumConverter))]
    public TalkProvider? Provider { get; set; }

    /// <summary>
    ///     Provider-specific options with string values only. Use <see cref="ProviderSettings" /> for numbers, booleans, or
    ///     nested objects.
    /// </summary>
    [JsonIgnore]
    [Obsolete("Use ProviderSettings, which also accepts numbers, booleans, and nested objects.")]
    public Dictionary<string, string> ProviderOptions { get; set; }

    /// <summary>
    ///     Provider-specific options. The available options depend on the selected <see cref="Provider" />, for example
    ///     name, language_code and audio_config for Google, voice_id and engine for Amazon, or model and speed for Deepgram.
    /// </summary>
    [JsonIgnore]
    public Dictionary<string, object> ProviderSettings { get; set; }

#pragma warning disable CS0618
    [JsonProperty("providerOptions", Order = 10)]
    private object SerializedProviderOptions => (object) this.ProviderSettings ?? this.ProviderOptions;
#pragma warning restore CS0618
}