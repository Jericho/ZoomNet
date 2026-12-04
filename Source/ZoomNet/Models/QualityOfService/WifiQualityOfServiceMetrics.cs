using System.Text.Json.Serialization;

namespace ZoomNet.Models.QualityOfService
{
	/// <summary>Quality of service data for WiFi.</summary>
	public class WifiQualityOfServiceMetrics
	{
		/// <summary>Gets or sets the maximum value of the wireless network's received signal strength indicator (RSSI).</summary>
		[JsonPropertyName("max_rssi")]
		public int Max { get; set; }

		/// <summary>Gets or sets the average value of the wireless network's received signal strength indicator (RSSI).</summary>
		[JsonPropertyName("avg_rssi")]
		public int Average { get; set; }

		/// <summary>Gets or sets the minimum value of the wireless network's received signal strength indicator (RSSI).</summary>
		[JsonPropertyName("min_rssi")]
		public int Min { get; set; }

		/// <summary>Gets or sets the unit of the wireless network's received signal strength indicator (RSSI).</summary>
		[JsonPropertyName("rssi_unit")]
		public string Unit { get; set; }
	}
}
