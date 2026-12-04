using System.Text.Json.Serialization;

namespace ZoomNet.Models
{
	/// <summary>Room tag summary.</summary>
	public class RoomTagSummary
	{
		/// <summary>Gets or sets the tag id.</summary>
		[JsonPropertyName("tag_id")]
		public string Id { get; set; }

		/// <summary>Gets or sets the name of the Zoom Room Tag.</summary>
		[JsonPropertyName("tag_name")]
		public string Name { get; set; }
	}
}
