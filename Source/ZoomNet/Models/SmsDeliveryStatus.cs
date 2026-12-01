using System.Runtime.Serialization;
using ZoomNet.Utilities;

namespace ZoomNet.Models
{
	/// <summary>SMS delivery status.</summary>
	public enum SmsDeliveryStatus
	{
		/// <summary>received.</summary>
		[EnumMember(Value = "received")]
		Received,

		/// <summary>Delivered.</summary>
		[EnumMember(Value = "delivered")]
		Delivered,

		/// <summary>Failed to send.</summary>
		[EnumMember(Value = "failed_to_send")]
		FailedToSend,

		/// <summary>Sent.</summary>
		[EnumMember(Value = "sent")]
		Sent,

		/// <summary>Failed to deliver.</summary>
		[EnumMember(Value = "failed_to_deliver")]
		FailedToDeliver,

		/// <summary>Unknown.</summary>
		[MultipleValuesEnumMember(DefaultValue = "unknown", OtherValues = new[] { "", null })]
		Unknown,
	}
}
