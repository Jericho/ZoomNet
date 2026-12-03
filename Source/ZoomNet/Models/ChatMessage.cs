using System;
using System.Text.Json.Serialization;
using ZoomNet.Json;

namespace ZoomNet.Models
{
	/// <summary>Chat message.</summary>
	public class ChatMessage
	{
		/// <summary>Gets or sets the mentions.</summary>
		[JsonPropertyName("at_items")]
		public ChatMention[] Mentions { get; set; }

		/// <summary>Gets or sets the bot message content in JSON format.</summary>
		[JsonPropertyName("bot_message")]
		[JsonConverter(typeof(RawStringConverter))]
		public string BotMessage { get; set; }

		/// <summary>Gets or sets the date and time at which the message was sent.</summary>
		[JsonPropertyName("date_time")]
		public DateTime SentOn { get; set; }

		/// <summary>Gets or sets the download URL of a message attachment.</summary>
		[JsonPropertyName("download_url")]
		public string DownloadUrl { get; set; }

		/// <summary>Gets or sets the first file's unique ID.</summary>
		[JsonPropertyName("file_id")]
		public string FirstFileId { get; set; }

		/// <summary>Gets or sets the first file's name.</summary>
		[JsonPropertyName("file_name")]
		public string FirstFileName { get; set; }

		/// <summary>Gets or sets the first file's size.</summary>
		[JsonPropertyName("file_size")]
		public int FirstFileSize { get; set; }

		/// <summary>Gets or sets the attached files.</summary>
		[JsonPropertyName("files")]
		public ChatMessageFileBasicInfo[] Files { get; set; }

		/// <summary>Gets or sets the unique identifier of the message.</summary>
		[JsonPropertyName("id")]
		public string Id { get; set; }

		/// <summary>Gets or sets the encryption metadata for a CMK Hybrid encrypted chat message.</summary>
		[JsonPropertyName("encryption_info")]
		public ChatMessageEncryptionInfo EncryptionInfo { get; set; }

		/// <summary>Gets or sets the interactive cards associated with the message.</summary>
		[JsonPropertyName("interactive_cards")]
		public ChatMessageInteractiveCard[] InteractiveCards { get; set; }

		/// <summary>Gets or sets the message content.</summary>
		[JsonPropertyName("message")]
		public string Message { get; set; }

		/// <summary>Gets or sets the message type.</summary>
		[JsonPropertyName("message_type")]
		public ChatMessageType Type { get; set; }

		/// <summary>Gets or sets the unique identifier of a reply.</summary>
		// <remarks>Returns only if the message is a reply message.</remarks>
		[JsonPropertyName("reactions")]
		public ChatMessageReaction[] Reactions { get; set; }

		/// <summary>Gets or sets the unique identifier of a reply.</summary>
		/// <remarks>Empty if the message is not a reply message.</remarks>
		[JsonPropertyName("reply_main_message_id")]
		public string ReplyId { get; set; }

		/// <summary>Gets or sets the timestamp of when the reply message was sent.</summary>
		/// <remarks>Empty if the message is not a reply message.</remarks>
		[JsonPropertyName("reply_main_message_timestamp")]
		public DateTime? RepliedOn { get; set; }

		/// <summary>Gets or sets the rich-text formatting information.</summary>
		[JsonPropertyName("rich_text")]
		public ChatMessageRichTextElement[] RichText { get; set; }

		/// <summary>Gets or sets the message sender's email address.</summary>
		/// <remarks>If the sender does not belong to the same account as the current user or is not the current user's contact, this field is empty.</remarks>
		[JsonPropertyName("sender")]
		public string SenderEmail { get; set; }

		/// <summary>Gets or sets the message sender's member ID.</summary>
		[JsonPropertyName("send_member_id")]
		public string SenderId { get; set; }

		/// <summary>Gets or sets the message sender's display name.</summary>
		[JsonPropertyName("sender_display_name")]
		public string SenderName { get; set; }

		/// <summary>Gets or sets the message status.</summary>
		[JsonPropertyName("status")]
		public ChatMessageStatus Status { get; set; }

		/// <summary>Gets or sets the timestamp of the message.</summary>
		[JsonPropertyName("timestamp")]
		public DateTime Timestamp { get; set; }
	}
}
