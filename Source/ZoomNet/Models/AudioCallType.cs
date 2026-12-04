using System.Runtime.Serialization;

namespace ZoomNet.Models
{
	/// <summary>Audio call types.</summary>
	public enum AudioCallType
	{
		/// <summary>Call in.</summary>
		[EnumMember(Value = "call-in")]
		CallIn,

		/// <summary>Call out.</summary>
		[EnumMember(Value = "call-out")]
		CallOut,
	}
}
