using System;
using System.Text.Json.Serialization;
using ZoomNet.Json;

namespace ZoomNet.Models
{
	/// <summary>Metrics of a participant.</summary>
	public class DashboardParticipant
	{
		/// <summary>Gets or sets the participant's screen share connection type.</summary>
		[JsonPropertyName("aic_disclaimer")]
		public AiCompanionDisclaimerStatus AiCompanionDisclaimerStatus { get; set; }

		/// <summary>Gets or sets the participant's screen share connection type.</summary>
		[JsonPropertyName("as_connection_type")]
		public ConnectionType ScreenshareConnectionType { get; set; }

		/// <summary>Gets or sets the information about the meeting participant's audio call.</summary>
		[JsonPropertyName("audio_call")]
		public AudioCallInfo[] AudioCall { get; set; }

		/// <summary>Gets or sets the participant's audio quality.</summary>
		/// <remarks>
		/// The API only returns this value when the Meeting quality scores and network alerts
		/// on Dashboard setting is enabled in the Zoom Web Portal and the Show meeting quality
		/// score and network alerts on Dashboard option is selected in Account Settings.
		/// </remarks>
		[JsonPropertyName("audio_quality")]
		public QualityType AudioQuality { get; set; }

		/// <summary>Gets or sets the participant's breakout room ID.</summary>
		[JsonPropertyName("bo_mtg_id")]
		public string BreakoutRoomId { get; set; }

		/// <summary>Gets or sets the participant's browser name.</summary>
		[JsonPropertyName("browser_name")]
		public string BrowserName { get; set; }

		/// <summary>Gets or sets the browser version.</summary>
		[JsonPropertyName("browser_version")]
		public string BrowserVersion { get; set; }

		/// <summary>Gets or sets the client software version or SDK version.</summary>
		[JsonPropertyName("client")]
		public string Client { get; set; }

		/// <summary>Gets or sets the participant connection type.</summary>
		[JsonPropertyName("connection_type")]
		public ConnectionType ConnectionType { get; set; }

		/// <summary>Gets or sets a participant identifier.</summary>
		/// <remarks>This value can be numbers or characters, up to a maximum length of 15 characters.</remarks>
		[JsonPropertyName("customer_key")]
		public string CustomerKey { get; set; }

		/// <summary>Gets or sets the data center the participant is leveraging to join the meeting.</summary>
		[JsonPropertyName("data_center")]
		public string DataCenter { get; set; }

		/// <summary>Gets or sets the device used by the participant to join the meeting.</summary>
		[JsonPropertyName("device")]
		[JsonConverter(typeof(ParticipantDeviceConverter))]
		public ParticipantDevice Device { get; set; }

		/// <summary>Gets or sets the name of the device.</summary>
		[JsonPropertyName("device_name")]
		public string DeviceName { get; set; }

		/// <summary>Gets the device(s) used by the participant to join the meeting.</summary>
		[Obsolete("This property is deprecated. Use the Device property instead.")]
		public ParticipantDevice[] Devices
		{
			get { return new ParticipantDevice[] { Device }; }
		}

		/// <summary>Gets or sets the participant's PC domain.</summary>
		[JsonPropertyName("domain")]
		public string Domain { get; set; }

		/// <summary>Gets or sets the Email address of the participant.</summary>
		[JsonPropertyName("email")]
		public string Email { get; set; }

		/// <summary>Gets or sets the meeting participant's SIP From header URI.</summary>
		/// <remarks>The API only returns this response when the participant joins a meeting via SIP.</remarks>
		[JsonPropertyName("from_sip_uri")]
		public string FromSipUri { get; set; }

		/// <summary>Gets or sets the data center where participant's meeting data is stored.</summary>
		/// <remarks>Includes a semicolon-separated list of HTTP Tunnel (HT), Cloud Room Connector (CRC), and Real-Time Web Gateway (RWG) location information.</remarks>
		[JsonPropertyName("full_data_center")]
		public string FullDataCenter { get; set; }

		/// <summary>Gets or sets the participant's group ID.</summary>
		[JsonPropertyName("groupId")]
		public string GroupId { get; set; }

		/// <summary>Gets or sets the participant's hard disk ID.</summary>
		[JsonPropertyName("harddisk_id")]
		public string HardDiskId { get; set; }

		/// <summary>Gets or sets a value indicating whether the meeting was archived.</summary>
		[JsonPropertyName("has_archiving")]
		public bool Archived { get; set; }

		/// <summary>Gets or sets the Universally unique identifier of the participant.</summary>
		[JsonPropertyName("id")]
		public string Id { get; set; }

		/// <summary>Gets or sets the participant's internal IP addresses.</summary>
		[JsonPropertyName("internal_ip_addresses")]
		public string[] InternalIpAddresses { get; set; }

		/// <summary>Gets or sets the participant's IP address.</summary>
		[JsonPropertyName("ip_address")]
		public string IpAddress { get; set; }

		/// <summary>Gets or sets the time at which participant joined the meeting.</summary>
		[JsonPropertyName("join_time")]
		public DateTime JoinTime { get; set; }

		/// <summary>Gets or sets the Possible reasons for why participant left the meeting.</summary>
		[JsonPropertyName("leave_reason")]
		public string LeaveReason { get; set; }

		/// <summary>Gets or sets the time at which a participant left the meeting.</summary>
		/// <remarks>For live meetings, this field only returns if a participant has left the ongoing meeting.</remarks>
		[JsonPropertyName("leave_time")]
		public DateTime? LeaveTime { get; set; }

		/// <summary>Gets or sets the participant's location.</summary>
		[JsonPropertyName("location")]
		public string Location { get; set; }

		/// <summary>Gets or sets the participant's MAC address.</summary>
		/// <remarks>Empty value for any users who are not a part of the host's account (external users).</remarks>
		[JsonPropertyName("mac_addr")]
		public string MacAddress { get; set; }

		/// <summary>Gets or sets the unique identifier of the meeting in "long" format (represented as int64 data type in JSON).</summary>
		[JsonPropertyName("meeting_number")]
		[JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] // For some reason the API returns this value as a string rather than a number, so we need to allow reading from string
		public long? MeetingNumber { get; set; }

		/// <summary>Gets or sets the type of microphone that participant used during the meeting.</summary>
		/// <remarks>Empty value for any users who are not a part of the host's account (external users).</remarks>
		[JsonPropertyName("microphone")]
		public string Microphone { get; set; }

		/// <summary>Gets or sets the participant's network type.</summary>
		[JsonPropertyName("network_type")]
		public ParticipantNetwork NetworkType { get; set; }

		/// <summary>Gets or sets the optional archiving information.</summary>
		[JsonPropertyName("optional_archiving")]
		public string OptionalArchiving { get; set; }

		/// <summary>Gets or sets the device operation system.</summary>
		[JsonPropertyName("os")]
		public string OperatingSystem { get; set; }

		/// <summary>Gets or sets the device operation system version.</summary>
		[JsonPropertyName("os_version")]
		public string OperatingSystemVersion { get; set; }

		/// <summary>Gets or sets the participant's UUID.</summary>
		[JsonPropertyName("participant_uuid")]
		public string ParticipantUuid { get; set; }

		/// <summary>Gets or sets the name of participant's PC.</summary>
		[JsonPropertyName("pc_name")]
		public string PcName { get; set; }

		/// <summary>Gets or sets a value indicating whether the recording feature was used during the meeting.</summary>
		[JsonPropertyName("recording")]
		public bool Recorded { get; set; }

		/// <summary>Gets or sets the participant's unique registrant ID.</summary>
		/// <remarks>This field does not return if the type query parameter is the live value.</remarks>
		[JsonPropertyName("registrant_id")]
		public string RegistrantId { get; set; }

		/// <summary>Gets or sets the participant's role.</summary>
		[JsonPropertyName("role")]
		public string Role { get; set; }

		/// <summary>Gets or sets the participant's screen share quality.</summary>
		/// <remarks>
		/// The API only returns this value when the Meeting quality scores and network alerts
		/// on Dashboard setting is enabled in the Zoom Web Portal and the Show meeting quality
		/// score and network alerts on Dashboard option is selected in Account Settings.
		/// </remarks>
		[JsonPropertyName("screen_share_quality")]
		public QualityType ScreenShareQuality { get; set; }

		/// <summary>Gets or sets a value indicating whether the participant shared their application.</summary>
		[JsonPropertyName("share_application")]
		public bool SharedApplication { get; set; }

		/// <summary>Gets or sets a value indicating whether the participant shared their desktop.</summary>
		[JsonPropertyName("share_desktop")]
		public bool SharedDesktop { get; set; }

		/// <summary>Gets or sets a value indicating whether the participant shared their dashboard.</summary>
		[JsonPropertyName("share_dashboard")]
		public bool SharedDashboard { get; set; }

		/// <summary>Gets or sets a value indicating whether the participant shared their white-board during the screenshare.</summary>
		[JsonPropertyName("share_whiteboard")]
		public bool SharedWhiteboard { get; set; }

		/// <summary>Gets or sets the meeting participant's SIP (Session Initiation Protocol) Contact header URI.</summary>
		/// <remarks>The API only returns this response when the participant joins a meeting via SIP.</remarks>
		[JsonPropertyName("sip_uri")]
		public string SipUri { get; set; }

		/// <summary>Gets or sets the type of speaker participant used during the meeting.</summary>
		[JsonPropertyName("speaker")]
		public string Speaker { get; set; }

		/// <summary>Gets or sets the participant join meeting time cost, in seconds.</summary>
		[JsonPropertyName("total_jointime_cost")]
		public double TotalJointTimeCost { get; set; }

		/// <summary>Gets or sets the participant ID.</summary>
		[JsonPropertyName("user_id")]
		public string UserId { get; set; }

		/// <summary>Gets or sets the participant display name.</summary>
		[JsonPropertyName("user_name")]
		public string UserName { get; set; }

		/// <summary>Gets or sets the participant's Zoom Client version.</summary>
		[JsonPropertyName("version")]
		public string ClientVersion { get; set; }

		/// <summary>Gets or sets the participant's video connection type.</summary>
		[JsonPropertyName("video_connection_type")]
		public ConnectionType VideoConnectionType { get; set; }

		/// <summary>Gets or sets the participant's video quality.</summary>
		/// <remarks>
		/// The API only returns this value when the Meeting quality scores and network alerts
		/// on Dashboard setting is enabled in the Zoom Web Portal and the Show meeting quality
		/// score and network alerts on Dashboard option is selected in Account Settings.
		/// </remarks>
		[JsonPropertyName("video_quality")]
		public QualityType VideoQuality { get; set; }

		/// <summary>Gets or sets the participant's VDI plugin connection status.</summary>
		[JsonPropertyName("vdi_plugin_info_status")]
		public string VdiPluginInfoStatus { get; set; }

		/// <summary>Gets or sets the participant's VDI plugin fallback reason.</summary>
		[JsonPropertyName("vdi_plugin_info_fb_code_reason")]
		public string VdiPlginFallbackReason { get; set; }

		/// <summary>Gets or sets the unique identifier of the webinar in "long" format (represented as int64 data type in JSON).</summary>
		[JsonPropertyName("webinar_number")]
		[JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] // For some reason the API returns this value as a string rather than a number, so we need to allow reading from string
		public long? WebinarNumber { get; set; }

		/// <summary>Gets or sets the VDI thin client version.</summary>
		[JsonPropertyName("zoom_thin_client_plugin_version")]
		public string VdiPluginVersion { get; set; }
	}
}
