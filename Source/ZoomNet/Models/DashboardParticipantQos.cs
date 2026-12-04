using System;
using System.Text.Json.Serialization;
using ZoomNet.Models.QualityOfService;

namespace ZoomNet.Models
{
	/// <summary>Quality of service provided to a participant.</summary>
	public class DashboardParticipantQos
	{
		/// <summary>Gets or sets the value of metrics on screen share being sent from a Cloud Room Connector used by the participant to join the meeting.</summary>
		[JsonPropertyName("as_device_from_crc")]
		public PacketQualityOfServiceMetrics ScreenShareDeviceFromCrc { get; set; }

		/// <summary>Gets or sets the value of metrics on screen share received by a participant who joined the meeting via a Cloud Room Connector.</summary>
		[JsonPropertyName("as_device_to_crc")]
		public PacketQualityOfServiceMetrics ScreenShareDeviceToCrc { get; set; }

		/// <summary>Gets or sets screen share input data.</summary>
		[JsonPropertyName("as_input")]
		public VideoQualityOfServiceMetrics ScreenShareInput { get; set; }

		/// <summary>Gets or sets screen share output data.</summary>
		[JsonPropertyName("as_output")]
		public VideoQualityOfServiceMetrics ScreenShareOutput { get; set; }

		/// <summary>Gets or sets the value of metrics on audio being sent from a Cloud Room Connector used by the participant to join the meeting.</summary>
		[JsonPropertyName("audio_device_from_crc")]
		public PacketQualityOfServiceMetrics AudioDeviceFromCrc { get; set; }

		/// <summary>Gets or sets the value of metrics on audio received by a participant who joined the meeting via a Cloud Room Connector.</summary>
		[JsonPropertyName("audio_device_to_crc")]
		public PacketQualityOfServiceMetrics AudioDeviceToCrc { get; set; }

		/// <summary>Gets or sets audio input data.</summary>
		[JsonPropertyName("audio_input")]
		public PacketQualityOfServiceMetrics AudioInput { get; set; }

		/// <summary>Gets or sets audio output data.</summary>
		[JsonPropertyName("audio_output")]
		public PacketQualityOfServiceMetrics AudioOutput { get; set; }

		/// <summary>Gets or sets the CPU pressure level.</summary>
		[JsonPropertyName("cpu_pressure_level")]
		public CpuPressure CpuPressure { get; set; }

		/// <summary>Gets or sets the CPU usage data.</summary>
		[JsonPropertyName("cpu_usage")]
		public CpuUsage CpuUsage { get; set; }

		/// <summary>Gets or sets date-time of QOS.</summary>
		[JsonPropertyName("date_time")]
		public DateTime DateTime { get; set; }

		/// <summary>Gets or sets the value of metrics on video being sent from a Cloud Room Connector used by the participant to join the meeting.</summary>
		[JsonPropertyName("video_device_from_crc")]
		public VideoQualityOfServiceMetrics VideoDeviceFromCrc { get; set; }

		/// <summary>Gets or sets the value of metrics on video received by a participant who joined the meeting via a Cloud Room Connector.</summary>
		[JsonPropertyName("video_device_to_crc")]
		public VideoQualityOfServiceMetrics VideoDeviceToCrc { get; set; }

		/// <summary>Gets or sets video input data.</summary>
		[JsonPropertyName("video_input")]
		public VideoQualityOfServiceMetrics VideoInput { get; set; }

		/// <summary>Gets or sets video output data.</summary>
		[JsonPropertyName("video_output")]
		public VideoQualityOfServiceMetrics VideoOutput { get; set; }

		/// <summary>Gets or sets the metrics for screen sharing by a participant who joined the meeting via the web client.</summary>
		[JsonPropertyName("as_device_from_rwg")]
		public VideoQualityOfServiceMetrics ScreensharingFromWeb { get; set; }

		/// <summary>Gets or sets output metrics for screen sharing received by a participant who joined the meeting via the web client.</summary>
		[JsonPropertyName("as_device_to_rwg")]
		public VideoQualityOfServiceMetrics ScreensharingToWeb { get; set; }

		/// <summary>Gets or sets the metrics for audio sent by a participant who joined the meeting via the web client.</summary>
		[JsonPropertyName("audio_device_from_rwg")]
		public PacketQualityOfServiceMetrics AudioDeviceFromWeb { get; set; }

		/// <summary>Gets or sets the metrics for audio received by a participant who joined the meeting via web client.</summary>
		[JsonPropertyName("audio_device_to_rwg")]
		public PacketQualityOfServiceMetrics AudioDeviceToWeb { get; set; }

		/// <summary>Gets or sets the metrics for video input being sent by a participant who joined the meeting via the web client.</summary>
		[JsonPropertyName("video_device_from_rwg")]
		public VideoQualityOfServiceMetrics VideoDeviceFromWeb { get; set; }

		/// <summary>Gets or sets the metrics for video output being sent by a participant who joined the meeting via the web client.</summary>
		[JsonPropertyName("video_device_to_rwg")]
		public VideoQualityOfServiceMetrics VideoDeviceToWeb { get; set; }

		/// <summary>Gets or sets the QoS metrics for the wireless network's RSSI sent by a participant who joined the meeting through a wireless network.</summary>
		[JsonPropertyName("wifi_rssi")]
		public WifiQualityOfServiceMetrics WifiSignalStrength { get; set; }

		/// <summary>Gets or sets the metrics for audio socket breaks for a participant who joined the meeting.</summary>
		[JsonPropertyName("audio_socket_break")]
		public SocketBreakQualityOfServiceMetrics AudioSocketBreak { get; set; }

		/// <summary>Gets or sets the metrics for video socket breaks for a participant who joined the meeting.</summary>
		[JsonPropertyName("video_socket_break")]
		public SocketBreakQualityOfServiceMetrics VideoSocketBreak { get; set; }

		/// <summary>Gets or sets the metrics for screen sharing socket breaks for a participant who joined the meeting.</summary>
		[JsonPropertyName("as_socket_break")]
		public SocketBreakQualityOfServiceMetrics ScreenshareSocketBreak { get; set; }

		/// <summary>Gets or sets the metric for command socket breaks for a participant who joined the meeting.</summary>
		[JsonPropertyName("command_socket_break")]
		public SocketBreakQualityOfServiceMetrics CommandSocketBreak { get; set; }
	}
}
