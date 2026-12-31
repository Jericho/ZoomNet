using System.Text.Json.Serialization;

namespace ZoomNet.Models
{
	/// <summary>Chat message interactive card.</summary>
	public class ChatMessageInteractiveCard
	{
		/// <summary>Gets or sets the unique identifier of the interactive card.</summary>
		[JsonPropertyName("card_id")]
		public string Id { get; set; }

		/// <summary>Gets or sets the JSON representation of the interactive card.</summary>
		[JsonPropertyName("card_json")]
		public string Json { get; set; }
	}
}
