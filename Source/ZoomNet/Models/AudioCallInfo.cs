using System.Text.Json.Serialization;

namespace ZoomNet.Models
{
	/// <summary>Information about a meeting participant's audio call.</summary>
	public class AudioCallInfo
	{
		/// <summary>Gets or sets the call number.</summary>
		[JsonPropertyName("call_number")]
		public string CallNumber { get; set; }

		/// <summary>Gets or sets the call type.</summary>
		[JsonPropertyName("call_type")]
		public AudioCallType CallType { get; set; }

		/// <summary>Gets or sets the toll-free telephone number.</summary>
		[JsonPropertyName("zoom_number")]
		public string ZoomNumber { get; set; }
	}
}
