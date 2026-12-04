using System.Runtime.Serialization;

namespace ZoomNet.Models
{
	/// <summary>Indicates whether a message is an original message(unedited), an edited message, or a deleted message.</summary>
	public enum ChatMessageStatus
	{
		/// <summary>Deleted message.</summary>
		[EnumMember(Value = "Deleted")]
		Deleted,

		/// <summary>Edited message.</summary>
		[EnumMember(Value = "Edited")]
		Edited,

		/// <summary>Original (unedited) message.</summary>
		[EnumMember(Value = "Normal")]
		Original,
	}
}
