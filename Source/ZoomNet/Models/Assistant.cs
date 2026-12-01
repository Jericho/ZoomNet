using System.Text.Json.Serialization;

namespace ZoomNet.Models
{
	/// <summary>Assistant.</summary>
	public class Assistant
	{
		/// <summary>Gets or sets the assistant's email address.</summary>
		[JsonPropertyName("email")]
		public string Email { get; set; }

		/// <summary>Gets or sets the assistant id.</summary>
		[JsonPropertyName("id")]
		public string Id { get; set; }

		/// <summary>Gets or sets a value indicating whether the assistant can manage host private events.</summary>
		[JsonPropertyName("can_manage_host_private_event")]
		public bool CanManageHostPrivateEvent { get; set; } = false;

		/// <summary>Gets or sets the host's personal meeting ID.</summary>
		[JsonPropertyName("pmi")]
		public long HostPMI { get; set; }
	}
}
