using System.Diagnostics;
using System.Text.Json.Serialization;

namespace ZoomNet.Models
{
	/// <summary>Basic information about a chat channel member.</summary>
	public class ChatChannelMemberBasicInfo
	{
		/// <summary>Gets or sets the user ID of the channel member.</summary>
		/// <remarks>If the member does not belong to the same account as the current, this field will be empty.</remarks>
		[JsonPropertyName("id")]
		public string Id { get; set; }

		/// <summary>Gets or sets the id of the channel member.</summary>
		[JsonPropertyName("member_id")]
		public string MemberId { get; set; }

		/// <summary>Sets the user ID of the channel member.</summary>
		/// <remarks>If the member does not belong to the same account as the current, this field will be empty.</remarks>
		[JsonPropertyName("user_id")]
#if NET5_0_OR_GREATER
		[JsonIgnore(Condition = JsonIgnoreCondition.WhenWriting)]
#endif
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public string UserId
		{
			set { if (!string.IsNullOrEmpty(value)) Id = value; }
		}
	}
}
