using System;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using ZoomNet.Models;

namespace ZoomNet.Json
{
	/// <summary>
	/// Converts a <see cref="ParticipantDevice"/> to or from JSON.
	/// </summary>
	/// <seealso cref="JsonConverter" />
	internal class ParticipantDeviceConverter : ZoomNetJsonConverter<ParticipantDevice>
	{
		public override ParticipantDevice Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			switch (reader.TokenType)
			{
				case JsonTokenType.None:
				case JsonTokenType.Null:
				case JsonTokenType.String when string.IsNullOrWhiteSpace(reader.GetString()):
					return ParticipantDevice.Unknown;

				case JsonTokenType.String:
					var splitOption =
#if NET5_0_OR_GREATER
						StringSplitOptions.TrimEntries;
#else
						StringSplitOptions.None;
#endif

					// This logic is for legacy reason: Zoom used to include multiple devices in a single string, separated by " + ". For example: "Windows + Phone".
					// I don't think this logic is necesary anymore but I'm leaving it in place just in case.
					var stringValue = reader.GetString();
					var items = stringValue
						.Split(new[] { " + " }, splitOption)
						.Where(item => !long.TryParse(item, out _)) // Filter out values like "17763" which is a Windows build number. See https://github.com/Jericho/ZoomNet/issues/354 for details
						.Select(item => Convert(item))
						.ToArray();

					return items.Length > 0 ? items[0] : ParticipantDevice.Unknown;

				default:
					throw new JsonException("Unable to convert to ParticipantDevice");
			}
		}

		public override void Write(Utf8JsonWriter writer, ParticipantDevice value, JsonSerializerOptions options)
		{
			writer.WriteStringValue(value.ToEnumString());
		}

		private static ParticipantDevice Convert(string deviceAsString)
		{
			if (string.IsNullOrWhiteSpace(deviceAsString)) return ParticipantDevice.Unknown;

			// See https://github.com/Jericho/ZoomNet/issues/369 for details about the underlying problem
			// See https://github.com/Jericho/ZoomNet/issues/370 for details about this workaround
			if (deviceAsString.StartsWith("Web Browser", StringComparison.OrdinalIgnoreCase)) return ParticipantDevice.Web;

			// Ensure values such as "win 10+ 17763" are treated as "win 10"
			var plusSignIndex = deviceAsString.IndexOf('+');
			if (plusSignIndex > 0) deviceAsString = deviceAsString.Substring(0, plusSignIndex);

			return deviceAsString.Trim().ToEnum<ParticipantDevice>();
		}
	}
}
