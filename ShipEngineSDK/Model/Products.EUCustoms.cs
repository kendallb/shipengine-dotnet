// AMain addition to the generated Products model.
//
// The ShipEngine API accepts these EU customs product identifiers on packages[].products[], but the 3.2.1 SDK
// does not have them yet. They live in this partial so the generated Products.cs stays untouched. Remove this
// file once the official SDK adds the fields.

using System.Text.Json.Serialization;

namespace ShipEngineSDK.Model;

public partial class Products
{
    /// <summary>
    /// The standard manufacturer product identifier for the item, such as its GTIN (UPC/EAN).
    /// Shown in ShipStation as "Barcode &amp; UPC".
    /// </summary>
    /// <example>
    /// 0012345678905
    /// </example>
    [JsonPropertyName("manufacturer_product_id"), JsonPropertyOrder(15)]
    public string? ManufacturerProductId { get; set; }

    /// <summary>
    /// The type of identifier in <see cref="ManufacturerProductId"/>.
    /// </summary>
    /// <example>
    /// gtin
    /// </example>
    [JsonPropertyName("manufacturer_product_id_type"), JsonPropertyOrder(16)]
    public string? ManufacturerProductIdType { get; set; }

    /// <summary>
    /// A non-standard manufacturer product identifier for the item, such as the manufacturer's own part number.
    /// Shown in ShipStation as "NsManufacturerProductID".
    /// </summary>
    /// <example>
    /// TS-2024-BLK-M
    /// </example>
    [JsonPropertyName("manufacturer_ns_product_id"), JsonPropertyOrder(17)]
    public string? ManufacturerNsProductId { get; set; }
}
