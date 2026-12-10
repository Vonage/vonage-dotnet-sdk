#region
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Newtonsoft.Json;
#endregion

namespace Vonage.Messages.Webhooks;

/// <summary>
///     Represents details of an order.
/// </summary>
public class OrderDetails
{
    /// <summary>
    ///     The ID of the catalog containing the products in this order.
    /// </summary>
    [JsonPropertyName("catalog_id")]
    [JsonProperty("catalog_id")]
    public string CatalogId { get; set; }

    /// <summary>
    ///     The list of items.
    /// </summary>
    [JsonPropertyName("product_items")]
    [JsonProperty("product_items")]
    public List<ProductItem> ProductItems { get; set; }
}

/// <summary>
///     Represents an item.
/// </summary>
public struct ProductItem
{
    /// <summary>
    ///     The currency code representing the currency for this specific item.
    /// </summary>
    [JsonPropertyName("currency")]
    [JsonProperty("currency")]
    public string Currency { get; set; }

    /// <summary>
    ///     The unit price for this specific item.
    /// </summary>
    [JsonPropertyName("item_price")]
    [JsonProperty("item_price")]
    public string ItemPrice { get; set; }

    /// <summary>
    ///     The ID of the specific product being ordered.
    /// </summary>
    [JsonPropertyName("product_retailer_id")]
    [JsonProperty("product_retailer_id")]
    public string ProductRetailerId { get; set; }

    /// <summary>
    ///     The quantity ordered for this specific item.
    /// </summary>
    [JsonPropertyName("quantity")]
    [JsonProperty("quantity")]
    public string Quantity { get; set; }
}

/// <summary>
///     Represents the location details.
/// </summary>
public struct LocationDetails
{
    /// <summary>
    ///     Address of the location. Only displayed if name is present.
    /// </summary>
    [JsonPropertyName("address")]
    [JsonProperty("address")]
    public string Address { get; set; }

    /// <summary>
    ///     Latitude of the location.
    /// </summary>
    [JsonPropertyName("lat")]
    [JsonProperty("lat")]
    public decimal Latitude { get; set; }

    /// <summary>
    ///     Longitude of the location.
    /// </summary>
    [JsonPropertyName("long")]
    [JsonProperty("long")]
    public decimal Longitude { get; set; }

    /// <summary>
    ///     Name of the location.
    /// </summary>
    [JsonPropertyName("name")]
    [JsonProperty("name")]
    public string Name { get; set; }

    /// <summary>
    /// URL tied to the location, if provided by the sender.
    /// </summary>
    [JsonPropertyName("url")]
    [JsonProperty("url")]
    public Uri Url { get; set; }
}

/// <summary>
///     Represents a Reply details.
/// </summary>
public struct ReplyDetails
{
    /// <summary>
    ///     A description that may be added to the interactive options presented (available only on interactive lists).
    /// </summary>
    [JsonPropertyName("description")]
    [JsonProperty("description")]
    public string Description { get; set; }

    /// <summary>
    ///     An identifier to help identify the exact interactive message response.
    /// </summary>
    [JsonPropertyName("id")]
    [JsonProperty("id")]
    public string Id { get; set; }

    /// <summary>
    ///     The title displayed on the interactive option chosen.
    /// </summary>
    [JsonPropertyName("title")]
    [JsonProperty("title")]
    public string Title { get; set; }
}

/// <summary>
///     Channel specific metadata for SMS.
/// </summary>
public struct SmsDetails
{
    /// <summary>
    ///     The first word of the message sent to uppercase.
    /// </summary>
    [JsonPropertyName("keyword")]
    [JsonProperty("keyword")]
    public string Keyword { get; set; }

    /// <summary>
    ///     The number of inbound SMS messages concatenated together to comprise this message. SMS messages are 160 characters,
    ///     if an inbound message exceeds that size they are concatenated together to forma single message. This number
    ///     indicates how many messages formed this webhook.
    /// </summary>
    [JsonPropertyName("num_messages")]
    [JsonProperty("num_messages")]
    public string MessagesCount { get; set; }

    /// <summary>
    ///     The number of inbound SMS messages concatenated together to comprise this message. SMS messages are 160 characters,
    ///     if an inbound message exceeds that size they are concatenated together to forma single message. This number
    ///     indicates how many messages formed this webhook.
    /// </summary>
    [JsonPropertyName("total_count")]
    [JsonProperty("total_count")]
    public string TotalCount { get; set; }
}

/// <summary>
///     Represents details about the message usage.
/// </summary>
public struct UsageDetails
{
    /// <summary>
    ///     The charge currency in ISO 4217 format.
    /// </summary>
    [JsonPropertyName("currency")]
    [JsonProperty("currency")]
    public string Currency { get; set; }

    /// <summary>
    ///     The charge amount as a stringified number.
    /// </summary>
    [JsonPropertyName("price")]
    [JsonProperty("price")]
    public string Price { get; set; }
}

/// <summary>
///     Represents a details with an accessible URL.
/// </summary>
public struct UrlDetails
{
    /// <summary>
    ///     The publicly accessible URL of the attachment.
    /// </summary>
    [JsonPropertyName("url")]
    [JsonProperty("url")]
    public string Url { get; set; }

    /// <summary>
    ///     The filename of the attachment.
    /// </summary>
    [JsonPropertyName("name")]
    [JsonProperty("name")]
    public string Name { get; set; }

    /// <summary>
    ///     The caption text accompanying the attachment.
    /// </summary>
    [JsonPropertyName("caption")]
    [JsonProperty("caption")]
    public string Caption { get; set; }
}

/// <summary>
///     Represents content details for an attachment in an MMS message.
/// </summary>
/// <param name="Type">The MIME type of the content.</param>
/// <param name="Url">The publicly accessible URL of the content.</param>
public record ContentDetails(
    [property: JsonPropertyName("type")]
    [property: JsonProperty("type")]
    string Type,
    [property: JsonPropertyName("url")]
    [property: JsonProperty("url")]
    string Url);

/// <summary>
///     Represents the profile details.
/// </summary>
public struct ProfileDetails
{
    /// <summary>
    ///     The WhatsApp number's displayed profile name.
    /// </summary>
    [JsonPropertyName("name")]
    [JsonProperty("name")]
    public string Name { get; set; }
}

/// <summary>
///     This is only present for the Inbound Message where the user is quoting another message. It provides information
///     about the quoted message and/or the product message being responded to.
/// </summary>
public struct ContextDetails
{
    /// <summary>
    ///     The phone number of the original sender of the message being quoted in the E.164 format.
    /// </summary>
    [JsonPropertyName("message_from")]
    [JsonProperty("message_from")]
    public string MessageFrom { get; set; }

    /// <summary>
    ///     The UUID of the message being quoted.
    /// </summary>
    [JsonPropertyName("message_uuid")]
    [JsonProperty("message_uuid")]
    public string MessageUuid { get; set; }

    /// <summary>
    ///     An object containing details of a product from a product message being quoted or replied to using the 'Message
    ///     Business' option.
    /// </summary>
    [JsonPropertyName("whatsapp_referred_product")]
    [JsonProperty("whatsapp_referred_product")]
    public WhatsAppReferredProduct ReferredProduct { get; set; }
}

/// <summary>
///     An object containing details of a product from a product message being quoted or replied to using the 'Message
///     Business' option.
/// </summary>
public struct WhatsAppReferredProduct
{
    /// <summary>
    ///     The ID of the catalog associated with the product from the product message being quoted or replied to using the
    ///     'Message Business' option.
    /// </summary>
    [JsonPropertyName("catalog_id")]
    [JsonProperty("catalog_id")]
    public string CatalogId { get; set; }

    /// <summary>
    ///     The ID of the product from the product message being quoted or replied to using the 'Message Business' option.
    /// </summary>
    [JsonPropertyName("product_retailer_id")]
    [JsonProperty("product_retailer_id")]
    public string ProductRetailerId { get; set; }
}

/// <summary>
///     Represents information about the origin network of a message.
/// </summary>
/// <param name="NetworkCode">The network code of the originating carrier.</param>
public record Origin(
    [property: JsonPropertyName("network_code")]
    [property: JsonProperty("network_code")]
    string NetworkCode);

/// <summary>
///     Contains WhatsApp-specific details from an inbound message.
/// </summary>
public struct WhatsAppDetails
{
    /// <summary>
    ///     Referral information when the user clicked on a WhatsApp ad or link.
    /// </summary>
    [JsonPropertyName("referral")]
    [JsonProperty("referral")]
    public WhatsAppReferral Referral { get; set; }

    /// <summary>
    ///     Details of a product that was referenced in the message.
    /// </summary>
    [JsonPropertyName("whatsapp_referred_product")]
    [JsonProperty("whatsapp_referred_product")]
    public WhatsAppReferredProduct Referredproduct { get; set; }
}

/// <summary>
///     Contains referral information when a user initiates a conversation through a WhatsApp ad or link.
/// </summary>
/// <param name="Body">The body text of the ad.</param>
/// <param name="Headline">The headline of the ad.</param>
/// <param name="SourceId">The ID of the ad source.</param>
/// <param name="SourceType">The type of source (e.g., ad, post).</param>
/// <param name="SourceUrl">The URL of the source.</param>
/// <param name="MediaType">The type of media in the ad.</param>
/// <param name="ImageUrl">The URL of the image in the ad.</param>
/// <param name="VideoUrl">The URL of the video in the ad.</param>
/// <param name="ThumbnailUrl">The URL of the thumbnail image.</param>
/// <param name="ClickId">The click-to-WhatsApp ads click ID.</param>
public record WhatsAppReferral(
    [property: JsonPropertyName("body")]
    [property: JsonProperty("body")]
    string Body,
    [property: JsonPropertyName("headline")]
    [property: JsonProperty("headline")]
    string Headline,
    [property: JsonPropertyName("source_id")]
    [property: JsonProperty("source_id")]
    string SourceId,
    [property: JsonPropertyName("source_type")]
    [property: JsonProperty("source_type")]
    string SourceType,
    [property: JsonPropertyName("source_url")]
    [property: JsonProperty("source_url")]
    string SourceUrl,
    [property: JsonPropertyName("media_type")]
    [property: JsonProperty("media_type")]
    string MediaType,
    [property: JsonPropertyName("image_url")]
    [property: JsonProperty("image_url")]
    string ImageUrl,
    [property: JsonPropertyName("video_url")]
    [property: JsonProperty("video_url")]
    string VideoUrl,
    [property: JsonPropertyName("thumbnail_url")]
    [property: JsonProperty("thumbnail_url")]
    string ThumbnailUrl,
    [property: JsonPropertyName("ctwa_clid")]
    [property: JsonProperty("ctwa_clid")]
    string ClickId);

/// <summary>
///     Represents a contact shared in a WhatsApp contacts message.
/// </summary>
public class ContactDetails
{
    /// <summary>
    ///     The addresses of the contact.
    /// </summary>
    [JsonPropertyName("addresses")]
    [JsonProperty("addresses")]
    public List<ContactAddress> Addresses { get; set; }

    /// <summary>
    ///     The birthday of the contact.
    /// </summary>
    [JsonPropertyName("birthday")]
    [JsonProperty("birthday")]
    public string Birthday { get; set; }

    /// <summary>
    ///     The email addresses of the contact.
    /// </summary>
    [JsonPropertyName("emails")]
    [JsonProperty("emails")]
    public List<ContactEmail> Emails { get; set; }

    /// <summary>
    ///     The name of the contact.
    /// </summary>
    [JsonPropertyName("name")]
    [JsonProperty("name")]
    public ContactName Name { get; set; }

    /// <summary>
    ///     How the contact was shared: "contact_request" when the user tapped a REQUEST_CONTACT_INFO button, or "other".
    /// </summary>
    [JsonPropertyName("origin")]
    [JsonProperty("origin")]
    public string Origin { get; set; }

    /// <summary>
    ///     The phone numbers of the contact.
    /// </summary>
    [JsonPropertyName("phones")]
    [JsonProperty("phones")]
    public List<ContactPhone> Phones { get; set; }

    /// <summary>
    ///     The URLs of the contact.
    /// </summary>
    [JsonPropertyName("urls")]
    [JsonProperty("urls")]
    public List<ContactUrl> Urls { get; set; }
}

/// <summary>
///     Represents an address of a shared contact.
/// </summary>
/// <param name="Street">The street.</param>
/// <param name="Type">The type of address, "home" or "work".</param>
/// <param name="City">The city.</param>
/// <param name="State">The state.</param>
/// <param name="PostalCode">The postal or zip code.</param>
/// <param name="Country">The country.</param>
/// <param name="CountryCode">The country code.</param>
public record ContactAddress(
    [property: JsonPropertyName("street")]
    [property: JsonProperty("street")]
    string Street,
    [property: JsonPropertyName("type")]
    [property: JsonProperty("type")]
    string Type,
    [property: JsonPropertyName("city")]
    [property: JsonProperty("city")]
    string City,
    [property: JsonPropertyName("state")]
    [property: JsonProperty("state")]
    string State,
    [property: JsonPropertyName("postal_code")]
    [property: JsonProperty("postal_code")]
    string PostalCode,
    [property: JsonPropertyName("country")]
    [property: JsonProperty("country")]
    string Country,
    [property: JsonPropertyName("country_code")]
    [property: JsonProperty("country_code")]
    string CountryCode);

/// <summary>
///     Represents an email address of a shared contact.
/// </summary>
/// <param name="Email">The email address.</param>
/// <param name="Type">The type of email address, "home" or "work".</param>
public record ContactEmail(
    [property: JsonPropertyName("email")]
    [property: JsonProperty("email")]
    string Email,
    [property: JsonPropertyName("type")]
    [property: JsonProperty("type")]
    string Type);

/// <summary>
///     Represents the name of a shared contact.
/// </summary>
/// <param name="FormattedName">The full name.</param>
/// <param name="FirstName">The first name.</param>
/// <param name="LastName">The last name.</param>
/// <param name="MiddleName">The middle name.</param>
/// <param name="Prefix">The prefix.</param>
/// <param name="Suffix">The suffix.</param>
public record ContactName(
    [property: JsonPropertyName("formatted_name")]
    [property: JsonProperty("formatted_name")]
    string FormattedName,
    [property: JsonPropertyName("first_name")]
    [property: JsonProperty("first_name")]
    string FirstName,
    [property: JsonPropertyName("last_name")]
    [property: JsonProperty("last_name")]
    string LastName,
    [property: JsonPropertyName("middle_name")]
    [property: JsonProperty("middle_name")]
    string MiddleName,
    [property: JsonPropertyName("prefix")]
    [property: JsonProperty("prefix")]
    string Prefix,
    [property: JsonPropertyName("suffix")]
    [property: JsonProperty("suffix")]
    string Suffix);

/// <summary>
///     Represents a phone number of a shared contact.
/// </summary>
/// <param name="Phone">The phone number.</param>
/// <param name="Type">The type of phone number, "home" or "work".</param>
public record ContactPhone(
    [property: JsonPropertyName("phone")]
    [property: JsonProperty("phone")]
    string Phone,
    [property: JsonPropertyName("type")]
    [property: JsonProperty("type")]
    string Type);

/// <summary>
///     Represents a URL of a shared contact.
/// </summary>
/// <param name="Url">The URL.</param>
/// <param name="Type">The type of URL, "home" or "work".</param>
public record ContactUrl(
    [property: JsonPropertyName("url")]
    [property: JsonProperty("url")]
    string Url,
    [property: JsonPropertyName("type")]
    [property: JsonProperty("type")]
    string Type);