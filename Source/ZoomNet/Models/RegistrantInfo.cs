using System;
using System.Text.Json.Serialization;

namespace ZoomNet.Models
{
	/// <summary>Registrant info.</summary>
	public class RegistrantInfo
	{
		/// <summary>Gets or sets the unique identifier of the meeting or webinar.</summary>
		[JsonPropertyName("id")]
		public long EventId { get; set; }

		/// <summary>Gets or sets the URL for this registrant to join the meeting or webinar.</summary>
		[JsonPropertyName("join_url")]
		public string JoinUrl { get; set; }

		/// <summary>Gets or sets the registrant id.</summary>
		[JsonPropertyName("registrant_id")]
		public string Id { get; set; }

		/// <summary>Gets or sets the start time.</summary>
		[JsonPropertyName("start_time")]
		public DateTime StartTime { get; set; }

		/// <summary>Gets or sets the topic.</summary>
		[JsonPropertyName("topic")]
		public string Topic { get; set; }

		/// <summary>Gets or sets the status.</summary>
		[JsonPropertyName("status")]
		public RegistrantStatus Status { get; set; }

		/// <summary>Gets or sets the recording share URL.</summary>
		/// <remarks>Only returned for ended on-demand webinars when the registrant is approved. Not returned when the status is pending.</remarks>
		[JsonPropertyName("share_url")]
		public string ShareUrl { get; set; }
	}
}
