using System.Runtime.Serialization;

namespace ZoomNet.Models
{
	/// <summary>Enumeration to indicate the participant's AI Companion disclaimer status.</summary>
	public enum AiCompanionDisclaimerStatus
	{
		/// <summary>Unknown.</summary>
		[EnumMember(Value = "")]
		Unknown,

		/// <summary>No disclaimer.</summary>
		[EnumMember(Value = "no disclaimer")]
		NoDisclaimer,

		/// <summary>Agree.</summary>
		[EnumMember(Value = "agree")]
		Agree,

		/// <summary>Leave meeting.</summary>
		[EnumMember(Value = "leave meeting")]
		LeaveMeeting,

		/// <summary>Request to stop.</summary>
		[EnumMember(Value = "Request to stop")]
		RequestToStop,
	}
}
