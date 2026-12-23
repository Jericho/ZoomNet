using System.Runtime.Serialization;

namespace ZoomNet.Models.QualityOfService
{
	/// <summary>CPU pressure levels.</summary>
	public enum CpuPressureType
	{
		/// <summary>Unknown CPU pressure level.</summary>
		[EnumMember(Value = "")]
		Unknown,

		/// <summary>Normal CPU pressure level.</summary>
		[EnumMember(Value = "normal")]
		Normal,

		/// <summary>Fair CPU pressure level.</summary>
		[EnumMember(Value = "fair")]
		Fair,

		/// <summary>Serious CPU pressure level.</summary>
		[EnumMember(Value = "serious")]
		Serious,

		/// <summary>Critical CPU pressure level.</summary>
		[EnumMember(Value = "critical")]
		Critical,
	}
}
