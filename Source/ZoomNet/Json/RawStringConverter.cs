using System;
using System.Text.Json;

namespace ZoomNet.Json
{
	/// <summary>
	/// Converts a JSON object to a raw string.
	/// </summary>
	/// <seealso cref="ZoomNetJsonConverter{T}"/>
	internal class RawStringConverter : ZoomNetJsonConverter<string>
	{
		public override string Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
		{
			using (var jsonDoc = JsonDocument.ParseValue(ref reader))
			{
				return jsonDoc.RootElement.GetRawText();
			}
		}

		public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options)
		{
			throw new NotImplementedException();
		}
	}
}
