using System.Text.Json.Serialization;

namespace ZoomNet.Models
{
	/// <summary>The user who sent/received the SMS (as provided in API endpoints).</summary>
	public class SmsHistoryParticipant : SmsParticipantBase
	{
		/// <summary>Gets or sets the operator's extension ID.</summary>
		[JsonPropertyName("operator_ext_id")]
		public string OperatorExtensionId { get; set; }

		/// <summary>Gets or sets the operator's extension number.</summary>
		[JsonPropertyName("operator_ext_number")]
		public string OperatorExtensionNumber { get; set; }

		/// <summary>Gets or sets the operator's extension type.</summary>
		[JsonPropertyName("operator_ext_type")]
		public CallLogOwnerType OperatorExtensionType { get; set; }

		/// <summary>Gets or sets the operator's name.</summary>
		[JsonPropertyName("operator_name")]
		public string OperatorName { get; set; }

		/// <summary>Gets or sets owner.</summary>
		[JsonPropertyName("owner")]
		public SmsParticipantOwner Owner { get; set; }
	}
}
