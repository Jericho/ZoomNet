using System.Text.Json.Serialization;

namespace ZoomNet.Models
{
	/// <summary>
	/// User-specific whiteboard settings.
	/// </summary>
	public class WhiteboardUserSettings
	{
		/// <summary>Gets or sets a value indicating whether out-of-meeting whiteboard is enabled.</summary>
		[JsonPropertyName("out_meeting_advanced_whiteboard")]
		public bool EnableOutOfMeetingWhiteboard { get; set; }

		/// <summary>Gets or sets a value indicating whether in-meeting whiteboard is enabled.</summary>
		[JsonPropertyName("in_meeting_advanced_whiteboard")]
		public bool EnableInMeetingWhiteboard { get; set; }
	}
}
