using System.Runtime.Serialization;

namespace ZoomNet.Models
{
	/// <summary>Enumeration to indicate the type of license.</summary>
	public enum LicenseType
	{
		/// <summary>Meeting.</summary>
		[EnumMember(Value = "MEETING")]
		Meeting,

		/// <summary>Zoom Workplace Enterprise.</summary>
		[EnumMember(Value = "ZOOM_WORKPLACE_BUNDLE")]
		WorkPlaceBundle,
	}
}
