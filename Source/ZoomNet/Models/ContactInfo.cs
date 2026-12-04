using System.Text.Json.Serialization;

namespace ZoomNet.Models
{
	/// <summary>Contact information.</summary>
	public class ContactInfo : ContactBasicInfo
	{
		/// <summary>Gets or sets the contact's direct numbers.</summary>
		[JsonPropertyName("direct_numbers")]
		public string[] DirectNumbers { get; set; }

		/// <summary>Gets or sets the extension.</summary>
		[JsonPropertyName("extension_number")]
		public string ExtensionNumber { get; set; }

		/// <summary>Gets or sets the contact's job title.</summary>
		[JsonPropertyName("job_title")]
		public string JobTitle { get; set; }

		/// <summary>Gets or sets the contact's location.</summary>
		[JsonPropertyName("location")]
		public string Location { get; set; }

		/// <summary>Gets or sets the phone number.</summary>
		[JsonPropertyName("phone_number")]
		public string PhoneNumber { get; set; }

		/// <summary>Gets or sets the contact's phone numbers.</summary>
		[JsonPropertyName("phone_numbers")]
		public PhoneNumber[] PhoneNumbers { get; set; }

		/// <summary>Gets or sets the presence status.</summary>
		[JsonPropertyName("presence_status")]
		public PresenceStatus PresenceStatus { get; set; }
	}
}
