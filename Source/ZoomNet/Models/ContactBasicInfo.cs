using System.Text.Json.Serialization;

namespace ZoomNet.Models
{
	/// <summary>Contact basic information.</summary>
	public class ContactBasicInfo
	{
		/// <summary>Gets or sets the email address.</summary>
		[JsonPropertyName("email")]
		public string EmailAddress { get; set; }

		/// <summary>Gets or sets the first name.</summary>
		[JsonPropertyName("first_name")]
		public string FirstName { get; set; }

		/// <summary>Gets or sets the unique identifier.</summary>
		[JsonPropertyName("id")]
		public string Id { get; set; }

		/// <summary>Gets or sets the last name.</summary>
		[JsonPropertyName("last_name")]
		public string LastName { get; set; }

		/// <summary>Gets or sets the contact's member ID.</summary>
		[JsonPropertyName("member_id")]
		public string MemberId { get; set; }
	}
}
