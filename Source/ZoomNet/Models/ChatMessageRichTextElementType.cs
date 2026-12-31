using System.Runtime.Serialization;

namespace ZoomNet.Models
{
	/// <summary>Chat message rich text element types.</summary>
	public enum ChatMessageRichTextElementType
	{
		/// <summary>Bold.</summary>
		[EnumMember(Value = "Bold")]
		Bold,

		/// <summary>Italic.</summary>
		[EnumMember(Value = "Italic")]
		Italic,

		/// <summary>Strikethrough.</summary>
		[EnumMember(Value = "Strikethrough")]
		Strikethrough,

		/// <summary>Bulleted list.</summary>
		[EnumMember(Value = "BulletedList")]
		BulletedList,

		/// <summary>Numbered list.</summary>
		[EnumMember(Value = "NumberedList")]
		NumberedList,

		/// <summary>Underline.</summary>
		[EnumMember(Value = "Underline")]
		Underline,

		/// <summary>Font size.</summary>
		[EnumMember(Value = "FontSize")]
		FontSize,

		/// <summary>Font color.</summary>
		[EnumMember(Value = "FontColor")]
		FontColor,

		/// <summary>Background color.</summary>
		[EnumMember(Value = "BackgroundColor")]
		BackgroundColor,

		/// <summary>Left indent.</summary>
		[EnumMember(Value = "LeftIndent")]
		LeftIndent,

		/// <summary>Paragraph.</summary>
		[EnumMember(Value = "Paragraph")]
		Paragraph,

		/// <summary>Quote.</summary>
		[EnumMember(Value = "Quote")]
		Quote,

		/// <summary>Add link.</summary>
		[EnumMember(Value = "AddLink")]
		AddLink,
	}
}
