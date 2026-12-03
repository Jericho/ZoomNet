using System.Runtime.Serialization;

namespace ZoomNet.Models
{
	/// <summary>The common type of messages that indicates which type of file to include.</summary>
	public enum ChatMessageType
	{
		/// <summary>Plain text message.</summary>
		[EnumMember(Value = "plain_text_message")]
		PlainText,

		/// <summary>JPEG.</summary>
		[EnumMember(Value = "jpg_image_file")]
		Jpeg,

		/// <summary>Audio file.</summary>
		[EnumMember(Value = "audio_file")]
		Audio,

		/// <summary>Video file.</summary>
		[EnumMember(Value = "video_file")]
		Video,

		/// <summary>PNG.</summary>
		[EnumMember(Value = "png_image_file")]
		Png,

		/// <summary>GIF.</summary>
		[EnumMember(Value = "gif_file")]
		Gif,

		/// <summary>Giphy file.</summary>
		[EnumMember(Value = "giphy_file")]
		Giphy,

		/// <summary>Code snippet.</summary>
		[EnumMember(Value = "code_snippet")]
		CodeSnippet,

		/// <summary>File and text.</summary>
		[EnumMember(Value = "file_and_text")]
		FileAndText,

		/// <summary>Others.</summary>
		[EnumMember(Value = "others")]
		Others,
	}
}
