using System.Text.Json.Serialization;

namespace ZoomNet.Models
{
	/// <summary>Password requirements.</summary>
	public class PasswordRequirements
	{
		/// <summary>Gets or sets the maximum number of consecutive characters (for example, abcdef) allowed in a passcode.</summary>
		[JsonPropertyName("consecutive_characters_length")]
		public int MaxConsecutiveCharacters { get; set; }

		/// <summary>Gets or sets a value indicating whether password must contain at least one alphabetical letter.</summary>
		[JsonPropertyName("have_letter")]
		public bool AtLeastOneLetter { get; set; }

		/// <summary>Gets or sets a value indicating whether password must contain at least one number.</summary>
		[JsonPropertyName("have_number")]
		public bool AtLeastOneNumber { get; set; }

		/// <summary>Gets or sets a value indicating whether password must contain at least one special character.</summary>
		[JsonPropertyName("have_special_character")]
		public bool AtLeastOneSpecialCharacter { get; set; }

		/// <summary>Gets or sets a value indicating whether password must contain at least one uppercase and one lowercase character.</summary>
		[JsonPropertyName("have_upper_and_lower_characters")]
		public bool AtLeastOneUpperAndLowerCharacter { get; set; }

		/// <summary>Gets or sets the minimum required length.</summary>
		[JsonPropertyName("length")]
		public int MinimumLength { get; set; }

		/// <summary>Gets or sets a value indicating whether password must contain only numeric characters.</summary>
		[JsonPropertyName("only_allow_numeric")]
		public bool MustOnlyContainNumbers { get; set; }

		/// <summary>Gets or sets a value indicating whether users are informed when the provided passcode is weak.</summary>
		[JsonPropertyName("weak_enhance_detection")]
		public bool InformUserWhenPasscodeIsWeak { get; set; }
	}
}
