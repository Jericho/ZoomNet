using System;
using System.Text.Json.Serialization;

namespace ZoomNet.Models
{
	/// <summary>Summary information about a webinar.</summary>
	public class WebinarSummary : WebinarInfo
	{
		/// <summary>Gets or sets the webinar agenda.</summary>
		[JsonPropertyName("agenda")]
		public string Agenda { get; set; }

		/// <summary>Gets or sets the date and time when the webinar was created.</summary>
		[JsonPropertyName("created_at")]
		public DateTime CreatedOn { get; set; }

		/// <summary>Gets or sets the URL to join the webinar.</summary>
		[JsonPropertyName("join_url")]
		public string JoinUrl { get; set; }

		/// <summary>Gets or sets a value indicating whether the webinar is simulive.</summary>
		[JsonPropertyName("is_simulive")]
		public bool IsSimulive { get; set; }

		/// <summary>Gets or sets a value indicating whether the webinar is an events webinar.</summary>
		[JsonPropertyName("is_events_webinar")]
		public bool IsEventsWebinar { get; set; }
	}
}
