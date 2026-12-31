using System.Text.Json.Serialization;

namespace ZoomNet.Models
{
	/// <summary>
	/// Represents general user settings.
	/// </summary>
	public class GeneralUserSettings
	{
		/// <summary>Gets or sets a value indicating whether automatic direct sharing and connecting to Zoom Rooms using ultrasonic proximity signal is enabled.</summary>
		[JsonPropertyName("auto_zoom_room_proximity_connect")]
		public bool EnableAutoZoomRoomProximityConnect { get; set; }
	}
}
