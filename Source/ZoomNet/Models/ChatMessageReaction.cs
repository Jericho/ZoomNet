using System.Text.Json.Serialization;

namespace ZoomNet.Models
{
	/// <summary>Chat message reaction.</summary>
	public class ChatMessageReaction
	{
		/// <summary>Gets or sets the emoji's unicode value, in UTF-32 format.</summary>
		[JsonPropertyName("emoji")]
		public string Emoji { get; set; }

		/// <summary>Gets or sets the emoji's total usage count.</summary>
		[JsonPropertyName("total_count")]
		public long TotalCount { get; set; }

		/// <summary>Gets or sets the users who reacted with the emoji.</summary>
		[JsonPropertyName("senders")]
		public ChatChannelMemberBasicInfo[] Users { get; set; }
	}
}
