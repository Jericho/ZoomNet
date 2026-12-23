using System.Text.Json.Serialization;

namespace ZoomNet.Models.QualityOfService
{
	/// <summary>CPU pressure level metrics.</summary>
	public class CpuPressure
	{
		/// <summary>Gets or sets the system maximum cpu pressure level.</summary>
		[JsonPropertyName("system_min_cpu_pressure_level")]
		public CpuPressureType Min { get; set; }

		/// <summary>Gets or sets the Zoom average cpu usage.</summary>
		[JsonPropertyName("system_avg_cpu_pressure_level")]
		public CpuPressureType Average { get; set; }

		/// <summary>Gets or sets the Zoom maximum cpu usage.</summary>
		[JsonPropertyName("system_max_cpu_pressure_level")]
		public CpuPressureType Max { get; set; }
	}
}
