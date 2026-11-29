using System.Text.Json.Serialization;

namespace ZoomNet.Models
{
	/// <summary>Panelist.</summary>
	public class Panelist
	{
		/// <summary>Gets or sets the panelist's email address.</summary>
		[JsonPropertyName("email")]
		public string Email { get; set; }

		/// <summary>Gets or sets the panelist id.</summary>
		[JsonPropertyName("id")]
		public string Id { get; set; }

		/// <summary>Gets or sets the panelist's join URL.</summary>
		[JsonPropertyName("join_url")]
		public string JoinUrl { get; set; }

		/// <summary>Gets or sets the panelist's full name.</summary>
		[JsonPropertyName("name")]
		public string FullName { get; set; }

		/// <summary>Gets or sets the panelist's virtual background id.</summary>
		[JsonPropertyName("virtual_background_id")]
		public string VirtualBackgroundId { get; set; }

		/// <summary>Gets or sets the panelist's name tag id.</summary>
		[JsonPropertyName("name_tag_id")]
		public string NameTagId { get; set; }

		/// <summary>Gets or sets the panelist's name tag name.</summary>
		[JsonPropertyName("name_tag_name")]
		public string NameTagName { get; set; }

		/// <summary>Gets or sets the panelist's name tag pronouns.</summary>
		[JsonPropertyName("name_tag_pronouns")]
		public string NameTagPronouns { get; set; }

		/// <summary>Gets or sets the panelist's name tag description.</summary>
		[JsonPropertyName("name_tag_description")]
		public string NameTagDescription { get; set; }
	}
}
