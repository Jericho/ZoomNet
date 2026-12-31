using System.Text.Json.Serialization;

namespace ZoomNet.Models
{
	/// <summary>Chat message encryption information.</summary>
	public class ChatMessageEncryptionInfo
	{
		/// <summary>Gets or sets the key ID for retrieving the data key.</summary>
		[JsonPropertyName("key_id")]
		public string KeyId { get; set; }

		/// <summary>Gets or sets the Base64-encoded encryption context for retrieving the data key.</summary>
		[JsonPropertyName("encrypt_context")]
		public string EncryptContext { get; set; }

		/// <summary>Gets or sets the encrypted payload. After decryption, it returns the plaintext message content.</summary>
		[JsonPropertyName("encrypt_content")]
		public string Content { get; set; }

		/// <summary>Gets or sets the encryption algorithm used for the message content.</summary>
		[JsonPropertyName("encryption_algorithm")]
		public string EncryptionAlgorithm { get; set; }
	}
}
