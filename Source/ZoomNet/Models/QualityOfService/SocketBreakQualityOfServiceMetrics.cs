using System;
using System.Text.Json.Serialization;

namespace ZoomNet.Models.QualityOfService
{
	/// <summary>Quality of service data for socket breaks.</summary>
	public class SocketBreakQualityOfServiceMetrics
	{
		/// <summary>Gets or sets a value indicating whether the participant's audio socket broke.</summary>
		[JsonPropertyName("socket_break")]
		public bool Broke { get; set; }

		/// <summary>Gets or sets the participant's audio socket break time.</summary>
		[JsonPropertyName("socket_break_time")]
		public DateTime? BreakTime { get; set; }

		/// <summary>Gets or sets a value indicating whether the participant's audio socket recovered.</summary>
		[JsonPropertyName("socket_recover")]
		public bool Recovered { get; set; }

		/// <summary>Gets or sets the participant's audio socket recover time.</summary>
		[JsonPropertyName("socket_recover_time")]
		public DateTime? RecoverTime { get; set; }
	}
}
