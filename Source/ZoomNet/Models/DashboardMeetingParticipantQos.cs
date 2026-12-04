using System.Text.Json.Serialization;

namespace ZoomNet.Models
{
	/// <summary>Metrics of the quality of service experienced by a meeting participant.</summary>
	public class DashboardMeetingParticipantQos : DashboardParticipant
	{
		/// <summary>Gets or sets the type of camera used by participant during the meeting.</summary>
		[JsonPropertyName("camera")]
		public string Camera { get; set; }

		/// <summary>Gets or sets the health information.</summary>
		[JsonPropertyName("health")]
		public string Health { get; set; }

		/// <summary>Gets or sets participant's issue list.</summary>
		[JsonPropertyName("issue_list")]
		public string[] Issues { get; set; }

		/// <summary>Gets or sets the participant's universally unique ID (UUID).</summary>
		/// <remarks>
		/// If the participant joins the meeting by logging into Zoom, this value is the id value in the Get a user API response.
		/// If the participant joins the meeting without logging into Zoom, this returns an empty string value.
		/// </remarks>
		[JsonPropertyName("participant_user_id")]
		public string ParticipantUserId { get; set; }

		/// <summary>Gets or sets the call reconnection reason.</summary>
		[JsonPropertyName("rc_reason")]
		public string ReconnectReason { get; set; }

		/// <summary>Gets or sets the collection of quality of service data.</summary>
		[JsonPropertyName("user_qos")]
		public DashboardParticipantQos[] QualityOfServiceData { get; set; }
	}
}
