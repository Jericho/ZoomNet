using System.Text.Json.Serialization;

namespace ZoomNet.Models
{
	/// <summary>License information.</summary>
	public class LicenseInfo
	{
		/// <summary>Gets or sets the license option.</summary>
		[JsonPropertyName("license_option")]
		public LicenseOption Option { get; set; }

		/// <summary>Gets or sets the license type.</summary>
		[JsonPropertyName("license_type")]
		public LicenseType Type { get; set; }

		/// <summary>Gets or sets the subscription ID.</summary>
		[JsonPropertyName("subscription_id")]
		public string SubscriptionId { get; set; }
	}
}
