using System.Text.Json.Serialization;

namespace ZoomNet.Models
{
	/// <summary>Chat message rich text information.</summary>
	public class ChatMessageRichTextElement
	{
		/// <summary>Gets or sets the end position of the rich text element.</summary>
		[JsonPropertyName("end_position")]
		public long EndPosition { get; set; }

		/// <summary>Gets or sets the start position of the rich text element.</summary>
		[JsonPropertyName("start_position")]
		public long StartPosition { get; set; }

		/// <summary>Gets or sets the attribute values of a specific format_type.</summary>
		[JsonPropertyName("format_attr")]
		public string FormatAttribute { get; set; }

		/// <summary>Gets or sets the format type of the rich text element.</summary>
		[JsonPropertyName("format_type")]
		public ChatMessageRichTextElementType FormatType { get; set; }
	}
}
