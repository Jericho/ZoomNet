using System.Text.Json.Serialization;

namespace ZoomNet.Models
{
	/// <summary>A division.</summary>
	public class Division
	{
		/// <summary>Gets or sets the division id.</summary>
		[JsonPropertyName("division_id")]
		public string Id { get; set; }

		/// <summary>Gets or sets the name of the division.</summary>
		[JsonPropertyName("division_name")]
		public string Name { get; set; }

		/// <summary>Gets or sets the division description.</summary>
		[JsonPropertyName("division_description")]
		public string Description { get; set; }

		/// <summary>Gets or sets a value indicating whether this division is the main division.</summary>
		[JsonPropertyName("is_main_division")]
		public bool IsMainDivision { get; set; }
	}
}
