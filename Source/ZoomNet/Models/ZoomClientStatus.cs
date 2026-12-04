using System.Runtime.Serialization;

namespace ZoomNet.Models
{
	/// <summary>Enumeration to indicate the user's activity status in the Zoom client.</summary>
	public enum ZoomClientStatus
	{
		/// <summary>Active.</summary>
		[EnumMember(Value = "Active")]
		Active,

		/// <summary>Inactive.</summary>
		[EnumMember(Value = "Inactive")]
		Inactive,

		/// <summary>Unknown.</summary>
		[EnumMember(Value = "Unknown")]
		Unknown,
	}
}
