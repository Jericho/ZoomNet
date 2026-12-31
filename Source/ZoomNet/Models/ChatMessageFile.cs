using System;
using System.Text.Json.Serialization;

namespace ZoomNet.Models
{
	/// <summary>Chat message file information as received in meeting or webinar chat message file webhook events.</summary>
	public class ChatMessageFile : ChatMessageFileBasicInfo
	{
		/// <summary>Gets or sets the date and time the chat file was sent.</summary>
		[JsonPropertyName("date_time")]
		public DateTime? SentOn { get; set; }

		/// <summary>Gets or sets id of the user who uploaded the chat file. The value is blank for external users.</summary>
		/// <remarks>Available only in <see cref="Webhooks.MeetingChatMessageFileDownloadedEvent"/> and <see cref="Webhooks.WebinarChatMessageFileDownloadedEvent"/>.</remarks>
		[JsonPropertyName("file_owner_id")]
		public string OwnerId { get; set; }

		/// <summary>Gets or sets the live meeting or webinar chat file type.</summary>
		[JsonPropertyName("file_type")]
		public string Type { get; set; }

		/// <summary>Gets or sets the sender's email address.</summary>
		[JsonPropertyName("sender_email")]
		public string SenderEmail { get; set; }

		/// <summary>Gets or sets the sender's display name.</summary>
		[JsonPropertyName("sender_name")]
		public string SenderName { get; set; }

		/// <summary>Gets or sets the sender's session ID.</summary>
		[JsonPropertyName("sender_session_id")]
		public string SenderSessionId { get; set; }
	}
}
