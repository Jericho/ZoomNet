using System.Text.Json.Serialization;

namespace ZoomNet.Models
{
	/// <summary>Basic information about a chat message attachement.</summary>
	public class ChatMessageFileBasicInfo
	{
		/// <summary>Gets or sets the live meeting or webinar chat file download URL.</summary>
		[JsonPropertyName("download_url")]
		public string DownloadUrl { get; set; }

		/// <summary>Gets or sets the live meeting or webinar chat file uuid, in base64 encoded format.</summary>
		[JsonPropertyName("file_id")]
		public string Id { get; set; }

		/// <summary>Gets or sets the live meeting or webinar chat file name.</summary>
		[JsonPropertyName("file_name")]
		public string Name { get; set; }

		/// <summary>Gets or sets the live meeting or webinar chat file size, in bytes.</summary>
		[JsonPropertyName("file_size")]
		public long Size { get; set; }
	}
}
