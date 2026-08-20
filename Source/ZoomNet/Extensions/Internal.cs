using HttpMultipartParser;
using Pathoschild.Http.Client;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using ZoomNet.Json;
using ZoomNet.Models;
using ZoomNet.Utilities;

#pragma warning disable IDE0130 // Namespace does not match folder structure
namespace ZoomNet
#pragma warning restore IDE0130 // Namespace does not match folder structure
{
	/// <summary>
	/// Internal extension methods.
	/// </summary>
	internal static partial class Internal
	{
		internal enum UnixTimePrecision
		{
			Seconds = 0,
			Milliseconds = 1
		}

		private static readonly DateTime EPOCH = new(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
		private static readonly int DEFAULT_DEGREE_OF_PARALLELISM = Environment.ProcessorCount > 1 ? Environment.ProcessorCount / 2 : 1;
		private static readonly string[] ERROR_MESSAGE_NODE_NAMES = ["message", "error_message"];

		private static readonly Dictionary<Type, string> _typeAliases = new()
		{
			{ typeof(byte), "byte" },
			{ typeof(sbyte), "sbyte" },
			{ typeof(short), "short" },
			{ typeof(ushort), "ushort" },
			{ typeof(int), "int" },
			{ typeof(uint), "uint" },
			{ typeof(long), "long" },
			{ typeof(ulong), "ulong" },
			{ typeof(float), "float" },
			{ typeof(double), "double" },
			{ typeof(decimal), "decimal" },
			{ typeof(object), "object" },
			{ typeof(bool), "bool" },
			{ typeof(char), "char" },
			{ typeof(string), "string" },
			{ typeof(void), "void" },
			{ typeof(nint), "nint" }, // From C# 11 onwards
			{ typeof(nuint), "nuint" }, // From C# 11 onwards
		};

		/// <summary>
		/// Converts a 'unix time', which is expressed as the number of seconds (or milliseconds) since
		/// midnight on January 1st 1970, to a .Net <see cref="DateTime" />.
		/// </summary>
		/// <param name="unixTime">The unix time.</param>
		/// <param name="precision">The precision of the provided unix time.</param>
		/// <returns>
		/// The <see cref="DateTime" />.
		/// </returns>
		internal static DateTime FromUnixTime(this long unixTime, UnixTimePrecision precision = UnixTimePrecision.Seconds)
		{
			if (precision == UnixTimePrecision.Seconds) return EPOCH.AddSeconds(unixTime);
			if (precision == UnixTimePrecision.Milliseconds) return EPOCH.AddMilliseconds(unixTime);
			throw new ArgumentException($"Unknown precision: {precision}");
		}

		/// <summary>
		/// Converts a .Net <see cref="DateTime" /> into a 'Unix time', which is expressed as the number
		/// of seconds (or milliseconds) since midnight on January 1st 1970.
		/// </summary>
		/// <param name="date">The date.</param>
		/// <param name="precision">The desired precision.</param>
		/// <returns>
		/// The numer of seconds/milliseconds since midnight on January 1st 1970.
		/// </returns>
		internal static long ToUnixTime(this DateTime date, UnixTimePrecision precision = UnixTimePrecision.Seconds)
		{
			var diff = date.ToUniversalTime() - EPOCH;
			if (precision == UnixTimePrecision.Seconds) return Convert.ToInt64(diff.TotalSeconds);
			if (precision == UnixTimePrecision.Milliseconds) return Convert.ToInt64(diff.TotalMilliseconds);
			throw new ArgumentException($"Unknown precision: {precision}");
		}

		/// <summary>
		/// Converts a .Net <see cref="DateTime" /> into a string that can be accepted by the Zoom API.
		/// </summary>
		/// <param name="date">The date.</param>
		/// <param name="timeZone">The time zone.</param>
		/// <param name="dateOnly">Indicates if you want only the date to be converted to a string (ignoring the time).</param>
		/// <returns>
		/// The string representation of the date expressed in the Zoom format.
		/// </returns>
		internal static string ToZoomFormat(this DateTime? date, TimeZones? timeZone = null, bool dateOnly = false)
		{
			if (!date.HasValue) return null;
			return date.Value.ToZoomFormat(timeZone, dateOnly);
		}

		/// <summary>
		/// Converts a .Net <see cref="DateTime" /> into a string that can be accepted by the Zoom API.
		/// </summary>
		/// <param name="date">The date.</param>
		/// <param name="timeZone">The time zone.</param>
		/// <param name="dateOnly">Indicates if you want only the date to be converted to a string (ignoring the time).</param>
		/// <returns>
		/// The string representation of the date expressed in the Zoom format.
		/// </returns>
		internal static string ToZoomFormat(this DateTime date, TimeZones? timeZone = null, bool dateOnly = false)
		{
			const string dateOnlyFormat = "yyyy-MM-dd";
			const string defaultDateFormat = dateOnlyFormat + "'T'HH:mm:ss";
			const string utcDateFormat = defaultDateFormat + "'Z'";

			var utcFormat = dateOnly ? dateOnlyFormat : utcDateFormat;
			var otherTimeZoneFormat = dateOnly ? dateOnlyFormat : defaultDateFormat;
			var formattedDate = timeZone.HasValue && timeZone.Value == TimeZones.UTC ? date.ToUniversalTime().ToString(utcFormat) : date.ToString(otherTimeZoneFormat);

			return formattedDate;
		}

		/// <summary>
		/// Converts a <see cref="DateOnly" /> into a string that can be accepted by the Zoom API.
		/// </summary>
		/// <param name="date">The date.</param>
		/// <returns>
		/// The string representation of the date expressed in the Zoom format.
		/// </returns>
		internal static string ToZoomFormat(this DateOnly? date)
		{
			if (!date.HasValue) return null;
			return date.Value.ToZoomFormat();
		}

		/// <summary>
		/// Converts a <see cref="DateOnly" /> into a string that can be accepted by the Zoom API.
		/// </summary>
		/// <param name="date">The date.</param>
		/// <returns>
		/// The string representation of the date expressed in the Zoom format.
		/// </returns>
		internal static string ToZoomFormat(this DateOnly date)
		{
			return date.ToString("yyyy-MM-dd");
		}

		/// <summary>
		/// Reads the content of the HTTP response as string asynchronously.
		/// </summary>
		/// <param name="httpContent">The content.</param>
		/// <param name="fallbackEncoding">Optional. The encoding to use in case the encoding cannot be automatically determined. UTF-8 is used if this parameter is omitted.</param>
		/// <param name="cancellationToken">The cancellation token.</param>
		/// <returns>The string content of the response.</returns>
		/// <remarks>
		/// This method is an improvement over the built-in ReadAsStringAsync method
		/// because it can handle invalid charset returned in the response. For example
		/// you may be sending a request to an API that returns a blank charset or a
		/// misspelled one like 'utf8' instead of the correctly spelled 'utf-8'. The
		/// built-in method throws an exception if an invalid charset is specified
		/// while this method uses the UTF-8 encoding in that situation.
		///
		/// My motivation for writing this extension method was to work around a situation
		/// where the 3rd party API I was sending requests that would sometimes return 'utf8'
		/// as the charset and an exception would be thrown when I called the ReadAsStringAsync
		/// method to get the content of the response into a string because the .Net HttpClient
		/// would attempt to determine the proper encoding to use but it would fail due to
		/// the fact that the charset was misspelled. I contacted the vendor, asking them
		/// to either omit the charset or fix the misspelling but they didn't feel the need
		/// to fix this issue because:
		/// "in some programming languages, you can use the syntax utf8 instead of utf-8".
		/// In other words, they are happy to continue using the misspelled value which is
		/// supported by "some" programming languages instead of using the properly spelled
		/// value which is supported by all programming languages.
		/// </remarks>
		/// <example>
		/// <code>
		/// var httpRequest = new HttpRequestMessage
		/// {
		///     Method = HttpMethod.Get,
		///     RequestUri = new Uri("https://api.vendor.com/v1/endpoint")
		/// };
		/// var httpClient = new HttpClient();
		/// var response = await httpClient.SendAsync(httpRequest, CancellationToken.None).ConfigureAwait(false);
		/// var responseContent = await response.Content.ReadAsStringAsync(null).ConfigureAwait(false);
		/// </code>
		/// </example>
		internal static async Task<string> ReadAsStringAsync(this HttpContent httpContent, Encoding fallbackEncoding, CancellationToken cancellationToken = default)
		{
			var content = string.Empty;

			if (httpContent != null)
			{
#if NET5_0_OR_GREATER
				var contentStream = await httpContent.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
#else
				var contentStream = await httpContent.ReadAsStreamAsync().ConfigureAwait(false);
#endif
				var encoding = httpContent.GetEncoding(fallbackEncoding);

				// This is important: we must make a copy of the response stream otherwise we would get an
				// exception on subsequent attempts to read the content of the stream
				using var ms = Utils.MemoryStreamManager.GetStream();
				const int DefaultBufferSize = 81920;
				await contentStream.CopyToAsync(ms, DefaultBufferSize, cancellationToken).ConfigureAwait(false);
				ms.Position = 0;
				using var sr = new StreamReader(ms, encoding);
#if NET7_0_OR_GREATER
				content = await sr.ReadToEndAsync(cancellationToken).ConfigureAwait(false);
#else
				content = await sr.ReadToEndAsync().ConfigureAwait(false);
#endif

				// It's important to rewind the stream
				if (contentStream.CanSeek) contentStream.Position = 0;
			}

			return content;
		}

		/// <summary>
		/// Gets the encoding.
		/// </summary>
		/// <param name="content">The content.</param>
		/// <param name="fallbackEncoding">The encoding to fallback on if we can't determine how to response was encoded.</param>
		/// <returns>The encoding.</returns>
		/// <remarks>
		/// This method tries to get the encoding based on the charset or uses the
		/// 'fallbackEncoding' if the charset is empty or contains an invalid value.
		/// </remarks>
		/// <example>
		///   <code>
		/// var httpRequest = new HttpRequestMessage
		/// {
		/// Method = HttpMethod.Get,
		/// RequestUri = new Uri("https://my.api.com/v1/myendpoint")
		/// };
		/// var httpClient = new HttpClient();
		/// var response = await httpClient.SendAsync(httpRequest, CancellationToken.None).ConfigureAwait(false);
		/// var encoding = response.Content.GetEncoding(Encoding.UTF8);
		/// </code>
		/// </example>
		internal static Encoding GetEncoding(this HttpContent content, Encoding fallbackEncoding)
		{
			Encoding encoding = null;
			try
			{
				var charset = content?.Headers?.ContentType?.CharSet;
				if (!string.IsNullOrEmpty(charset))
				{
					encoding = Encoding.GetEncoding(charset);
				}
			}
			catch
			{
				// Ignore exceptions caused by invalid charset in the response
			}

			return encoding ?? fallbackEncoding ?? Encoding.UTF8;
		}

		/// <summary>
		/// Returns the value of a parameter or the default value if it doesn't exist.
		/// </summary>
		/// <param name="parser">The parser.</param>
		/// <param name="name">The name of the parameter.</param>
		/// <param name="defaultValue">The default value.</param>
		/// <returns>The value of the parameter.</returns>
		internal static string GetParameterValue(this MultipartFormDataParser parser, string name, string defaultValue)
		{
			if (parser.HasParameter(name)) return parser.GetParameterValue(name);
			else return defaultValue;
		}

		/// <summary>Asynchronously retrieve the JSON encoded response body and convert it to an object of the desired type.</summary>
		/// <typeparam name="T">The response model to deserialize into.</typeparam>
		/// <param name="response">The response.</param>
		/// <param name="propertyName">The name of the JSON property (or null if not applicable) where the desired data is stored.</param>
		/// <param name="throwIfPropertyIsMissing">Indicates if an exception should be thrown when the specified JSON property is missing from the response.</param>
		/// <param name="options">Options to control behavior Converter during parsing.</param>
		/// <returns>Returns the strongly typed object.</returns>
		/// <exception cref="ApiException">An error occurred processing the response.</exception>
		internal static Task<T> AsObject<T>(this IResponse response, string propertyName = null, bool throwIfPropertyIsMissing = true, JsonSerializerOptions options = null)
		{
			return response.Message.Content.AsObject<T>(propertyName, throwIfPropertyIsMissing, options);
		}

		/// <summary>Asynchronously retrieve the JSON encoded response body and convert it to an object of the desired type.</summary>
		/// <typeparam name="T">The response model to deserialize into.</typeparam>
		/// <param name="request">The request.</param>
		/// <param name="propertyName">The name of the JSON property (or null if not applicable) where the desired data is stored.</param>
		/// <param name="throwIfPropertyIsMissing">Indicates if an exception should be thrown when the specified JSON property is missing from the response.</param>
		/// <param name="options">Options to control behavior Converter during parsing.</param>
		/// <returns>Returns the strongly typed object.</returns>
		/// <exception cref="ApiException">An error occurred processing the response.</exception>
		internal static async Task<T> AsObject<T>(this IRequest request, string propertyName = null, bool throwIfPropertyIsMissing = true, JsonSerializerOptions options = null)
		{
			var response = await request.AsResponse().ConfigureAwait(false);
			return await response.AsObject<T>(propertyName, throwIfPropertyIsMissing, options).ConfigureAwait(false);
		}

		/// <summary>Asynchronously retrieve the JSON encoded content and convert it to a 'PaginatedResponse' object.</summary>
		/// <typeparam name="T">The response model to deserialize into.</typeparam>
		/// <param name="response">The response.</param>
		/// <param name="propertyName">The name of the JSON property (or null if not applicable) where the desired data is stored.</param>
		/// <param name="options">Options to control behavior Converter during parsing.</param>
		/// <returns>Returns the paginated response.</returns>
		/// <exception cref="ApiException">An error occurred processing the response.</exception>
		internal static Task<PaginatedResponse<T>> AsPaginatedResponse<T>(this IResponse response, string propertyName = null, JsonSerializerOptions options = null)
		{
			return response.Message.Content.AsPaginatedResponse<T>(propertyName, options);
		}

		/// <summary>Asynchronously retrieve the JSON encoded content and convert it to a 'PaginatedResponse' object.</summary>
		/// <typeparam name="T">The response model to deserialize into.</typeparam>
		/// <param name="request">The request.</param>
		/// <param name="propertyName">The name of the JSON property (or null if not applicable) where the desired data is stored.</param>
		/// <param name="options">Options to control behavior Converter during parsing.</param>
		/// <returns>Returns the paginated response.</returns>
		/// <exception cref="ApiException">An error occurred processing the response.</exception>
		internal static async Task<PaginatedResponse<T>> AsPaginatedResponse<T>(this IRequest request, string propertyName = null, JsonSerializerOptions options = null)
		{
			var response = await request.AsResponse().ConfigureAwait(false);
			return await response.AsPaginatedResponse<T>(propertyName, options).ConfigureAwait(false);
		}

		/// <summary>Asynchronously retrieve the JSON encoded response body and convert it to a 'PaginatedResponseWithToken' object.</summary>
		/// <typeparam name="T">The response model to deserialize into.</typeparam>
		/// <param name="response">The response.</param>
		/// <param name="propertyName">The name of the JSON property (or null if not applicable) where the desired data is stored.</param>
		/// <param name="options">Options to control behavior Converter during parsing.</param>
		/// <returns>Returns the paginated response.</returns>
		/// <exception cref="ApiException">An error occurred processing the response.</exception>
		internal static Task<PaginatedResponseWithToken<T>> AsPaginatedResponseWithToken<T>(this IResponse response, string propertyName, JsonSerializerOptions options = null)
		{
			return response.Message.Content.AsPaginatedResponseWithToken<T>(propertyName, options);
		}

		/// <summary>Asynchronously retrieve the JSON encoded response body and convert it to a 'PaginatedResponseWithToken' object.</summary>
		/// <typeparam name="T">The response model to deserialize into.</typeparam>
		/// <param name="request">The request.</param>
		/// <param name="propertyName">The name of the JSON property (or null if not applicable) where the desired data is stored.</param>
		/// <param name="options">Options to control behavior Converter during parsing.</param>
		/// <returns>Returns the paginated response.</returns>
		/// <exception cref="ApiException">An error occurred processing the response.</exception>
		internal static async Task<PaginatedResponseWithToken<T>> AsPaginatedResponseWithToken<T>(this IRequest request, string propertyName, JsonSerializerOptions options = null)
		{
			var response = await request.AsResponse().ConfigureAwait(false);
			return await response.AsPaginatedResponseWithToken<T>(propertyName, options).ConfigureAwait(false);
		}

		/// <summary>Asynchronously retrieve the JSON encoded response body and convert it to a 'PaginatedResponseWithToken' object.</summary>
		/// <typeparam name="T">The response model to deserialize into.</typeparam>
		/// <param name="response">The response.</param>
		/// <param name="propertyName">The name of the JSON property (or null if not applicable) where the desired data is stored.</param>
		/// <param name="options">Options to control behavior Converter during parsing.</param>
		/// <returns>Returns the paginated response.</returns>
		/// <exception cref="ApiException">An error occurred processing the response.</exception>
		internal static Task<PaginatedResponseWithTokenAndDateRange<T>> AsPaginatedResponseWithTokenAndDateRange<T>(this IResponse response, string propertyName, JsonSerializerOptions options = null)
		{
			return response.Message.Content.AsPaginatedResponseWithTokenAndDateRange<T>(propertyName, options);
		}

		/// <summary>Asynchronously retrieve the JSON encoded response body and convert it to a 'PaginatedResponseWithToken' object.</summary>
		/// <typeparam name="T">The response model to deserialize into.</typeparam>
		/// <param name="request">The request.</param>
		/// <param name="propertyName">The name of the JSON property (or null if not applicable) where the desired data is stored.</param>
		/// <param name="options">Options to control behavior Converter during parsing.</param>
		/// <returns>The paginated response.</returns>
		/// <exception cref="ApiException">An error occurred processing the response.</exception>
		internal static async Task<PaginatedResponseWithTokenAndDateRange<T>> AsPaginatedResponseWithTokenAndDateRange<T>(this IRequest request, string propertyName, JsonSerializerOptions options = null)
		{
			var response = await request.AsResponse().ConfigureAwait(false);
			return await response.AsPaginatedResponseWithTokenAndDateRange<T>(propertyName, options).ConfigureAwait(false);
		}

		/// <summary>
		/// Creates a paginated synchronization response by deserializing the specified property from the response content.
		/// </summary>
		/// <typeparam name="T">The type of the items contained in the paginated synchronization response.</typeparam>
		/// <param name="response">The response containing the content to deserialize.</param>
		/// <param name="propertyName">The name of the property in the response content to deserialize as a paginated synchronization response.</param>
		/// <param name="options">The options to use when deserializing the JSON content. If null, default serialization options are used.</param>
		/// <returns>The paginated response.</returns>
		internal static Task<PaginatedSyncResponse<T>> AsPaginatedSyncResponse<T>(this IResponse response, string propertyName, JsonSerializerOptions options = null)
		{
			return response.Message.Content.AsPaginatedSyncResponse<T>(propertyName, options);
		}

		/// <summary>
		/// Asynchronously converts the HTTP request into a paginated synchronization response by deserializing the specified
		/// property from the response content.
		/// </summary>
		/// <typeparam name="T">The type of the items contained in the paginated response.</typeparam>
		/// <param name="request">The HTTP request to execute and convert into a paginated synchronization response.</param>
		/// <param name="propertyName">The name of the property in the JSON response that contains the paginated data.</param>
		/// <param name="options">The options to use when deserializing the JSON response. If null, default serialization options are used.</param>
		/// <returns>The paginated response.</returns>
		internal static async Task<PaginatedSyncResponse<T>> AsPaginatedSyncResponse<T>(this IRequest request, string propertyName, JsonSerializerOptions options = null)
		{
			var response = await request.AsResponse().ConfigureAwait(false);
			return await response.AsPaginatedSyncResponse<T>(propertyName, options).ConfigureAwait(false);
		}

		/// <summary>Get a JSON representation of the response.</summary>
		/// <exception cref="ApiException">An error occurred processing the response.</exception>
		internal static Task<JsonElement> AsJson(this IResponse response, string propertyName = null, bool throwIfPropertyIsMissing = true)
		{
			return response.Message.Content.AsJson(propertyName, throwIfPropertyIsMissing);
		}

		/// <summary>Get a JSON representation of the response.</summary>
		/// <exception cref="ApiException">An error occurred processing the response.</exception>
		internal static async Task<JsonElement> AsJson(this IRequest request, string propertyName = null, bool throwIfPropertyIsMissing = true)
		{
			var response = await request.AsResponse().ConfigureAwait(false);
			return await response.AsJson(propertyName, throwIfPropertyIsMissing).ConfigureAwait(false);
		}

		/// <summary>
		/// Replace the current error handler which treats HTTP200 as success with a handler that treats HTTP200 as failure.
		/// </summary>
		/// <param name="request">The request.</param>
		/// <param name="customExceptionMessage">An optional custom error message.</param>
		/// <returns>Returns the request builder for chaining.</returns>
		internal static IRequest WithHttp200TreatedAsFailure(this IRequest request, string customExceptionMessage = null)
		{
			var errorHandler = request.Filters.OfType<ZoomErrorHandler>().Single();
			var diagnosticStore = errorHandler.DiagnosticStore;

			return request
				.WithoutFilter<ZoomErrorHandler>()
				.WithFilter(new ZoomErrorHandler(diagnosticStore, true, customExceptionMessage, errorHandler.ClientOptions));
		}

		/// <summary>Set the body content of the HTTP request.</summary>
		/// <typeparam name="T">The type of object to serialize into a JSON string.</typeparam>
		/// <param name="request">The request.</param>
		/// <param name="body">The value to serialize into the HTTP body content.</param>
		/// <param name="omitCharSet">Indicates if the charset should be omitted from the 'Content-Type' request header.</param>
		/// <returns>Returns the request builder for chaining.</returns>
		/// <remarks>
		/// This method is equivalent to IRequest.AsBody&lt;T&gt;(T body) because omitting the media type
		/// causes the first formatter in MediaTypeFormatterCollection to be used by default and the first
		/// formatter happens to be the JSON formatter. However, I don't feel good about relying on the
		/// default ordering of the items in the MediaTypeFormatterCollection.
		/// </remarks>
		internal static IRequest WithJsonBody<T>(this IRequest request, T body, bool omitCharSet = false)
		{
			return request.WithBody(bodyBuilder =>
			{
				var httpContent = bodyBuilder.Model(body, new MediaTypeHeaderValue("application/json"));

				if (omitCharSet && !string.IsNullOrEmpty(httpContent.Headers.ContentType.CharSet))
				{
					httpContent.Headers.ContentType.CharSet = string.Empty;
				}

				return httpContent;
			});
		}

		/// <summary>Asynchronously retrieve the response body as a <see cref="string"/>.</summary>
		/// <param name="response">The response.</param>
		/// <param name="encoding">The encoding. You can leave this parameter null and the encoding will be
		/// automatically calculated based on the charset in the response. Also, UTF-8
		/// encoding will be used if the charset is absent from the response, is blank
		/// or contains an invalid value.</param>
		/// <returns>Returns the response body, or <c>null</c> if the response has no body.</returns>
		/// <exception cref="ApiException">An error occurred processing the response.</exception>
		internal static Task<string> AsString(this IResponse response, Encoding encoding)
		{
			return response.Message.Content.ReadAsStringAsync(encoding);
		}

		/// <summary>Asynchronously retrieve the response body as a <see cref="string"/>.</summary>
		/// <param name="request">The request.</param>
		/// <param name="encoding">The encoding. You can leave this parameter null and the encoding will be
		/// automatically calculated based on the charset in the response. Also, UTF-8
		/// encoding will be used if the charset is absent from the response, is blank
		/// or contains an invalid value.</param>
		/// <returns>Returns the response body, or <c>null</c> if the response has no body.</returns>
		/// <exception cref="ApiException">An error occurred processing the response.</exception>
		internal static async Task<string> AsString(this IRequest request, Encoding encoding)
		{
			IResponse response = await request.AsResponse().ConfigureAwait(false);
			return await response.AsString(encoding).ConfigureAwait(false);
		}

		/// <summary>
		///  Converts the value of the current System.TimeSpan object to its equivalent string
		///  representation by using a human readable format.
		/// </summary>
		/// <param name="timeSpan">The time span.</param>
		/// <returns>Returns the human readable representation of the TimeSpan.</returns>
		internal static string ToDurationString(this TimeSpan timeSpan)
		{
			static void AppendFormatIfNecessary(StringBuilder stringBuilder, string timePart, int value)
			{
				if (value <= 0) return;
				stringBuilder.Append($" {value} {timePart}{(value > 1 ? "s" : string.Empty)}");
			}

			// In case the TimeSpan is extremely short
			if (timeSpan.TotalMilliseconds <= 1) return "1 millisecond";

			var result = new StringBuilder();
			AppendFormatIfNecessary(result, "day", timeSpan.Days);
			AppendFormatIfNecessary(result, "hour", timeSpan.Hours);
			AppendFormatIfNecessary(result, "minute", timeSpan.Minutes);
			AppendFormatIfNecessary(result, "second", timeSpan.Seconds);
			AppendFormatIfNecessary(result, "millisecond", timeSpan.Milliseconds);
			return result.ToString().Trim();
		}

		/// <summary>
		/// Ensure that a string starts with a given prefix.
		/// </summary>
		/// <param name="value">The value.</param>
		/// <param name="prefix">The prefix.</param>
		/// <returns>The value including the prefix.</returns>
		internal static string EnsureStartsWith(this string value, string prefix)
		{
			return !string.IsNullOrEmpty(value) && value.StartsWith(prefix) ? value : string.Concat(prefix, value);
		}

		/// <summary>
		/// Ensure that a string ends with a given suffix.
		/// </summary>
		/// <param name="value">The value.</param>
		/// <param name="suffix">The sufix.</param>
		/// <returns>The value including the suffix.</returns>
		internal static string EnsureEndsWith(this string value, string suffix)
		{
			return !string.IsNullOrEmpty(value) && value.EndsWith(suffix) ? value : string.Concat(value, suffix);
		}

		/// <summary>
		/// Retrieves a nested property from a <see cref="JsonElement"/> using a path expression, optionally throwing an
		/// exception if the property is not found.
		/// </summary>
		/// <remarks>This method enables traversal of nested JSON properties by specifying a path with segments
		/// separated by the chosen character. It is useful for accessing deeply nested values without manually iterating
		/// through each property.</remarks>
		/// <param name="element">The <see cref="JsonElement"/> to search for the property.</param>
		/// <param name="path">A path expression specifying the property to retrieve, with segments separated by <paramref name="splitChar"/>.</param>
		/// <param name="throwIfMissing">Indicates whether to throw an <see cref="ArgumentException"/> if the specified property is not found. If <see
		/// langword="false"/>, the method returns <see langword="null"/> when the property is missing.</param>
		/// <param name="splitChar">The character used to separate segments in <paramref name="path"/>. Defaults to '/'.</param>
		/// <returns>A <see cref="JsonElement"/> representing the requested property if found; otherwise, <see langword="null"/> if
		/// <paramref name="throwIfMissing"/> is <see langword="false"/> and the property is missing.</returns>
		/// <exception cref="ArgumentException">Thrown if the specified property path does not exist and <paramref name="throwIfMissing"/> is <see
		/// langword="true"/>.</exception>
		internal static JsonElement? GetProperty(this JsonElement element, string path, bool throwIfMissing = true, char splitChar = '/')
		{
			ArgumentNullException.ThrowIfNull(path);

			var property = element;
			var span = path.AsSpan();
			int start = 0;
			while (start <= span.Length)
			{
				int idx = start >= span.Length ? -1 : span.Slice(start).IndexOf(splitChar);
				ReadOnlySpan<char> partSpan = idx == -1 ? span.Slice(start) : span.Slice(start, idx);
				string part = partSpan.ToString();
				if (!property.TryGetProperty(part, out property))
				{
					if (throwIfMissing) throw new ArgumentException($"Unable to find '{path}'", nameof(path));
					return null;
				}

				if (idx == -1) break;
				start += idx + 1;
			}

			return property;
		}

		/// <summary>
		/// Retrieves the value of a property from the specified JSON element using a path expression, returning a default
		/// value if the property is not found or cannot be converted to the specified type.
		/// </summary>
		/// <typeparam name="T">The type to which the property value is converted and returned.</typeparam>
		/// <param name="element">The JSON element from which to retrieve the property value.</param>
		/// <param name="path">The path expression identifying the property to retrieve. Path segments are separated by the specified split
		/// character.</param>
		/// <param name="defaultValue">The value to return if the property is not found or cannot be converted to the specified type.</param>
		/// <param name="splitChar">The character used to separate segments in the path expression. Defaults to '/'.</param>
		/// <returns>The value of the property converted to type T if found and convertible; otherwise, the specified default value.</returns>
		internal static T GetPropertyValue<T>(this JsonElement element, string path, T defaultValue, char splitChar = '/')
		{
			return element.GetPropertyValue([path], defaultValue, false, splitChar);
		}

		/// <summary>
		/// Retrieves the value of the first property in a JSON element matching one of the specified paths, returning a
		/// default value if the property is not found or cannot be converted to the specified type.
		/// </summary>
		/// <typeparam name="T">The type to which the property value will be converted and returned.</typeparam>
		/// <param name="element">The JSON element from which to retrieve the property value.</param>
		/// <param name="paths">An array of property path strings to search for within the JSON element. Each path may represent a nested
		/// property, separated by the specified split character.</param>
		/// <param name="defaultValue">The value to return if none of the specified property paths are found or if the value cannot be converted to the
		/// specified type.</param>
		/// <param name="splitChar">The character used to separate segments in each property path. Defaults to '/'.</param>
		/// <returns>The value of the property converted to type T if found; otherwise, the specified default value.</returns>
		internal static T GetPropertyValue<T>(this JsonElement element, string[] paths, T defaultValue, char splitChar = '/')
		{
			return element.GetPropertyValue(paths, defaultValue, false, splitChar);
		}

		/// <summary>
		/// Retrieves the value of a property from a JSON element at the specified path and converts it to the specified type.
		/// An exception is thrown if the property is not found.
		/// </summary>
		/// <typeparam name="T">The type to which the property value will be converted.</typeparam>
		/// <param name="element">The JSON element from which to retrieve the property value.</param>
		/// <param name="path">The path to the property within the JSON element. The path should use the specified split character to separate
		/// levels.</param>
		/// <param name="splitChar">The character used to separate levels in the property path. Defaults to '/'.</param>
		/// <returns>The value of the property at the specified path, converted to type T.</returns>
		internal static T GetPropertyValue<T>(this JsonElement element, string path, char splitChar = '/')
		{
			return element.GetPropertyValue<T>([path], default, true, splitChar);
		}

		/// <summary>
		/// Retrieves the value of the first property in a JSON element matching one of the specified paths.
		/// An exception is thrown if none of the properties are found.
		/// </summary>
		/// <typeparam name="T">The type to which the property value will be converted and returned.</typeparam>
		/// <param name="element">The JSON element from which to retrieve the property value.</param>
		/// <param name="paths">An array of strings representing the segments of the property path to traverse within the JSON element.</param>
		/// <param name="splitChar">The character used to split each path segment into sub-segments. Defaults to '/'.</param>
		/// <returns>The value of the property at the specified path, converted to the specified type <typeparamref name="T"/>.</returns>
		internal static T GetPropertyValue<T>(this JsonElement element, string[] paths, char splitChar = '/')
		{
			return element.GetPropertyValue<T>(paths, default, true, splitChar);
		}

		internal static Task<TResult[]> ForEachAsync<T, TResult>(this IEnumerable<T> items, Func<T, Task<TResult>> action, CancellationToken cancellationToken) => ForEachAsync(items, action, DEFAULT_DEGREE_OF_PARALLELISM, cancellationToken);

		internal static Task<TResult[]> ForEachAsync<T, TResult>(this IEnumerable<T> items, Func<T, int, Task<TResult>> action, CancellationToken cancellationToken) => ForEachAsync(items, action, DEFAULT_DEGREE_OF_PARALLELISM);

		internal static async Task<TResult[]> ForEachAsync<T, TResult>(this IEnumerable<T> items, Func<T, Task<TResult>> action, int maxDegreeOfParalellism, CancellationToken cancellationToken)
		{
			var allTasks = new List<Task<TResult>>();
			using var throttler = new SemaphoreSlim(initialCount: maxDegreeOfParalellism);
			foreach (var item in items)
			{
				await throttler.WaitAsync(cancellationToken);
				allTasks.Add(
					Task.Run(async () =>
					{
						try
						{
							return await action(item).ConfigureAwait(false);
						}
						finally
						{
							throttler.Release();
						}
					}));
			}

			var results = await Task.WhenAll(allTasks).ConfigureAwait(false);
			return results;
		}

		internal static async Task<TResult[]> ForEachAsync<T, TResult>(this IEnumerable<T> items, Func<T, int, Task<TResult>> action, int maxDegreeOfParalellism)
		{
			var allTasks = new List<Task<TResult>>();
			using var throttler = new SemaphoreSlim(initialCount: maxDegreeOfParalellism);
			foreach (var (item, index) in items.Select((value, i) => (value, i)))
			{
				await throttler.WaitAsync();
				allTasks.Add(
					Task.Run(async () =>
					{
						try
						{
							return await action(item, index).ConfigureAwait(false);
						}
						finally
						{
							throttler.Release();
						}
					}));
			}

			var results = await Task.WhenAll(allTasks).ConfigureAwait(false);
			return results;
		}

		internal static Task ForEachAsync<T>(this IEnumerable<T> items, Func<T, Task> action) => ForEachAsync(items, action, DEFAULT_DEGREE_OF_PARALLELISM);

		internal static Task ForEachAsync<T>(this IEnumerable<T> items, Func<T, int, Task> action) => ForEachAsync(items, action, DEFAULT_DEGREE_OF_PARALLELISM);

		internal static async Task ForEachAsync<T>(this IEnumerable<T> items, Func<T, Task> action, int maxDegreeOfParalellism)
		{
			var allTasks = new List<Task>();
			using var throttler = new SemaphoreSlim(initialCount: maxDegreeOfParalellism);
			foreach (var item in items)
			{
				await throttler.WaitAsync();
				allTasks.Add(
					Task.Run(async () =>
					{
						try
						{
							await action(item).ConfigureAwait(false);
						}
						finally
						{
							throttler.Release();
						}
					}));
			}

			await Task.WhenAll(allTasks).ConfigureAwait(false);
		}

		internal static async Task ForEachAsync<T>(this IEnumerable<T> items, Func<T, int, Task> action, int maxDegreeOfParalellism)
		{
			var allTasks = new List<Task>();
			using var throttler = new SemaphoreSlim(initialCount: maxDegreeOfParalellism);
			foreach (var (item, index) in items.Select((value, i) => (value, i)))
			{
				await throttler.WaitAsync();
				allTasks.Add(
					Task.Run(async () =>
					{
						try
						{
							await action(item, index).ConfigureAwait(false);
						}
						finally
						{
							throttler.Release();
						}
					}));
			}

			await Task.WhenAll(allTasks).ConfigureAwait(false);
		}

		/// <summary>
		/// Gets the attribute of the specified type.
		/// </summary>
		/// <typeparam name="T">The type of the desired attribute.</typeparam>
		/// <param name="enumVal">The enum value.</param>
		/// <returns>The attribute.</returns>
		internal static T GetAttributeOfType<T>(this Enum enumVal)
			where T : Attribute
		{
			return enumVal.GetType()
				.GetTypeInfo()
				.DeclaredMembers
				.SingleOrDefault(x => x.Name == enumVal.ToString())
				?.GetCustomAttribute<T>(false);
		}

		/// <summary>
		/// Indicates if an object contain a numerical value.
		/// </summary>
		/// <param name="value">The object.</param>
		/// <returns>A boolean indicating if the object contains a numerical value.</returns>
		internal static bool IsNumber(this object value)
		{
			return value is sbyte
				   || value is byte
				   || value is short
				   || value is ushort
				   || value is int
				   || value is uint
				   || value is long
				   || value is ulong
				   || value is float
				   || value is double
				   || value is decimal;
		}

		/// <summary>
		/// Returns the first value for a specified header stored in the System.Net.Http.Headers.HttpHeaderscollection.
		/// </summary>
		/// <param name="headers">The HTTP headers.</param>
		/// <param name="name">The specified header to return value for.</param>
		/// <returns>A string.</returns>
		internal static string GetValue(this HttpHeaders headers, string name)
		{
			if (headers == null) return null;

			if (headers.TryGetValues(name, out IEnumerable<string> values))
			{
				return values.FirstOrDefault();
			}

			return null;
		}

		internal static IEnumerable<KeyValuePair<string, string>> ParseQuerystring(this Uri uri)
		{
			// Non-allocating span-based parser to minimize allocations on hot paths.
			var q = uri?.Query;
			var result = new List<KeyValuePair<string, string>>();
			if (string.IsNullOrEmpty(q)) return result;

			ReadOnlySpan<char> span = q.AsSpan();
			if (span.Length > 0 && span[0] == '?') span = span.Slice(1);

			int i = 0;
			while (i < span.Length)
			{
				// find next '&' without using range index/slice syntax for compatibility
				int amp = -1;
				for (int k = i; k < span.Length; k++)
				{
					if (span[k] == '&')
					{
						amp = k - i;
						break;
					}
				}

				ReadOnlySpan<char> segment = amp == -1 ? span.Slice(i) : span.Slice(i, amp);

				// split on '='
				int eq = segment.IndexOf('=');
				ReadOnlySpan<char> rawKey, rawValue;
				if (eq == -1)
				{
					rawKey = segment;
					rawValue = default;
				}
				else
				{
					rawKey = segment.Slice(0, eq);
					rawValue = segment.Slice(eq + 1);
				}

				// trim spaces from key and value (mimic string.Trim())
				string key = TrimToString(rawKey);
				string value = rawValue.Length == 0 ? null : TrimToString(rawValue);

				result.Add(new KeyValuePair<string, string>(key, value));

				if (amp == -1) break;
				i += amp + 1;
			}

			return result;

			static string TrimToString(ReadOnlySpan<char> s)
			{
				int start = 0, end = s.Length - 1;
				while (start <= end && char.IsWhiteSpace(s[start])) start++;
				while (end >= start && char.IsWhiteSpace(s[end])) end--;
				if (start == 0 && end == s.Length - 1) return s.ToString();
				if (end < start) return string.Empty;
				return s.Slice(start, end - start + 1).ToString();
			}
		}

		internal static async Task<(bool IsError, string ErrorMessage, int? ErrorCode)> GetErrorMessageAsync(this HttpResponseMessage message)
		{
			// Default error code
			int? errorCode = null;

			// Default error message
			var errorMessage = $"{(int)message.StatusCode}: {message.ReasonPhrase}";

			/*
				In case of an error, the Zoom API returns a JSON string that looks like this:
				{
					"code": 300,
					"message": "This meeting has not registration required: 544993922"
				}

				Sometimes, the JSON string contains additional info like this example:
				{
					"code":300,
					"message":"Validation Failed.",
					"errors":[
						{
							"field":"settings.jbh_time",
							"message":"Invalid parameter: jbh_time."
						}
					]
				}

				Sometimes the JSON looks like this:
				{
					"code":0, <-- zero does not indicate an error, it means the call was successful
					"error_message":"success",
					"join_token":"5x6iLL-zVfunMn2aTqWyGpYtCsycqATNCEWjYjM3jlcr3gDxpMvlUhii312nEz66S77F9AyL9OKjWCje1YZmAw4PGDwjIyWNPK06mmDwVy-YNZ4THcChRA6i_qkBZwGma0Yl3cOaNFHTOxoujXpxCHFLlN0zFfAptN_QWGSFUlm_1BdHV2M6vVl9NWBuLdCUXZfwejRKQRgeLaKMr0YPAckm394PRbKeuRww2n7R67hsOomOucyv9oqYYKM6POlx8L0u2gkLdxs5c63bnqH0ddqdnI6hZWUPE3C3NGA2f89UHn9K7JA1Fr9D3WsIbV1SdX93eleLhu4x8S944-sB6N4k3Kza7Bv02ZtWoiH6Pp0pxjT_xzmgKKoUhqUifFljDZVMe4CZkKmEwXHn_a-aygB1bVuecqX3hzM2YefiZal2ptsPSoFMEUYRrlv6vvfXxWth2S6WqdQpV9xWFZbEG2vfSTalha9hWRH_pglbW9JtRbXcGmSte3ojyg.XkfvFa_R929hCh69"
				}
				See: https://developers.zoom.us/docs/api/events/#tag/sessions/GET/zoom_events/events/{eventId}/sessions/{sessionId}/join_token
			*/

			try
			{
				var jsonResponse = await message.Content.ParseZoomResponseAsync().ConfigureAwait(false);
				if (jsonResponse.ValueKind == JsonValueKind.Object)
				{
					errorCode = jsonResponse.TryGetProperty("code", out JsonElement jsonErrorCode) ? jsonErrorCode.GetInt32() : null;
					errorMessage = jsonResponse.GetPropertyValue(ERROR_MESSAGE_NODE_NAMES, errorCode.HasValue ? $"Error code: {errorCode}" : errorMessage, false);
					if (jsonResponse.TryGetProperty("errors", out JsonElement jsonErrorDetails))
					{
						var errorDetails = string.Join(
							" ",
							jsonErrorDetails
								.EnumerateArray()
								.Select(jsonErrorDetail =>
								{
									var field = jsonErrorDetail.TryGetProperty("field", out JsonElement jsonField) ? jsonField.GetString() : string.Empty;
									var message = jsonErrorDetail.TryGetProperty("message", out JsonElement jsonErrorMessage) ? jsonErrorMessage.GetString() : string.Empty;
									return $"{field} {message}".Trim();
								})
								.Where(message => !string.IsNullOrEmpty(message)));

						if (!string.IsNullOrEmpty(errorDetails)) errorMessage += $" {errorDetails}";
					}

					return (errorCode.HasValue && errorCode.Value != 0, errorMessage, errorCode);
				}
			}
			catch
			{
				// Intentionally ignore parsing errors
			}

			return (!message.IsSuccessStatusCode, errorMessage, errorCode);
		}

		internal static async Task<Stream> CompressAsync(this Stream source, CancellationToken cancellationToken = default)
		{
			const int bufferSize = 81920; // Default buffer size used by Stream.CopyToAsync(stream)
			var compressedStream = new MemoryStream();
			using (var gzip = new GZipStream(compressedStream, CompressionMode.Compress, true))
			{
				await source.CopyToAsync(gzip, bufferSize, cancellationToken).ConfigureAwait(false);
			}

			compressedStream.Position = 0;
			return compressedStream;
		}

		internal static async Task<Stream> DecompressAsync(this Stream source)
		{
			var decompressedStream = new MemoryStream();
			using (var gzip = new GZipStream(source, CompressionMode.Decompress, true))
			{
				await gzip.CopyToAsync(decompressedStream).ConfigureAwait(false);
			}

			decompressedStream.Position = 0;
			return decompressedStream;
		}

		/// <summary>Convert an enum to its string representation.</summary>
		/// <typeparam name="T">The enum type.</typeparam>
		/// <param name="enumValue">The value.</param>
		/// <returns>The string representation of the enum value.</returns>
		/// <remarks>Inspired by: https://stackoverflow.com/questions/10418651/using-enummemberattribute-and-doing-automatic-string-conversions .</remarks>
		internal static string ToEnumString<T>(this T enumValue)
			where T : Enum
		{
			if (ZoomNet.Json.StringEnumConverter<T>.TryConvert(enumValue, out var stringValue, false)) return stringValue;

			// Until September 2026 the fallback value was the name of the enum value which was different than the fallback
			// logic in StringEnumConverter<T>.Write where the integer value of the enum is used as the fallback.
			//
			// The fallback logic here was changed to be consistent with StringEnumConverter<T>.Write.
			// See: https://github.com/Jericho/ZoomNet/issues/520
			return Convert.ToInt32(enumValue).ToString();
		}

		internal static bool TryToEnumString<T>(this T enumValue, out string stringValue, bool throwWhenUndefined = true)
			where T : Enum => ZoomNet.Json.StringEnumConverter<T>.TryConvert(enumValue, out stringValue, throwWhenUndefined);

		/// <summary>Parses a string into its corresponding enum value.</summary>
		/// <typeparam name="T">The enum type.</typeparam>
		/// <param name="str">The string value.</param>
		/// <returns>The enum representation of the string value.</returns>
		internal static T ToEnum<T>(this string str)
			where T : Enum => ZoomNet.Json.StringEnumConverter<T>.Convert(str);

		internal static bool TryToEnum<T>(this string str, out T enumValue)
			where T : Enum => ZoomNet.Json.StringEnumConverter<T>.TryConvert(str, out enumValue);

		internal static T ToObject<T>(this JsonElement element, JsonSerializerOptions options = null)
		{
			if (element.ValueKind == JsonValueKind.Null) return default;
#if NET5_0_OR_GREATER
			return element.Deserialize<T>(options ?? JsonFormatter.DefaultDeserializerOptions);
#else
			return JsonSerializer.Deserialize<T>(element.GetRawText(), options ?? JsonFormatter.DefaultDeserializerOptions);
#endif
		}

		internal static void Add<T>(this JsonObject jsonObject, string propertyName, T value)
		{
			if (value is IEnumerable<T> items)
			{
				var jsonArray = new JsonArray(items.Select(item => JsonValue.Create(item)).ToArray());
				jsonObject.Add(propertyName, jsonArray);
			}
			else
			{
				jsonObject.Add(propertyName, JsonValue.Create(value));
			}
		}

		internal static string ToHexString(this byte[] bytes)
		{
			var result = new StringBuilder(bytes.Length * 2);
			for (int i = 0; i < bytes.Length; i++)
				result.Append(bytes[i].ToString("x2"));
			return result.ToString();
		}

		internal static string ToExactLength(this string source, int totalWidth, string postfix = "...", char paddingChar = ' ')
		{
			if (string.IsNullOrEmpty(source)) return new string(paddingChar, totalWidth);
			if (source.Length <= totalWidth) return source.PadRight(totalWidth, paddingChar);
			var result = $"{source.Substring(0, totalWidth - (postfix?.Length ?? 0))}{postfix ?? string.Empty}";
			return result;
		}

		internal static bool IsNullableType(this Type type)
		{
			return type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>);
		}

		internal static string GetFriendlyName(this Type type)
		{
			if (_typeAliases.TryGetValue(type, out string typeAlias)) return typeAlias;
			return type.FullName;
		}

		// From: https://stackoverflow.com/questions/4483886/how-can-i-get-a-count-of-the-total-number-of-digits-in-a-number/51099524#51099524
		internal static int GetNumberOfDigits(this int n)
		{
			if (n >= 0)
			{
				if (n < 10) return 1;
				if (n < 100) return 2;
				if (n < 1000) return 3;
				if (n < 10000) return 4;
				if (n < 100000) return 5;
				if (n < 1000000) return 6;
				if (n < 10000000) return 7;
				if (n < 100000000) return 8;
				if (n < 1000000000) return 9;
				return 10;
			}
			else
			{
				if (n > -10) return 2;
				if (n > -100) return 3;
				if (n > -1000) return 4;
				if (n > -10000) return 5;
				if (n > -100000) return 6;
				if (n > -1000000) return 7;
				if (n > -10000000) return 8;
				if (n > -100000000) return 9;
				if (n > -1000000000) return 10;
				return 11;
			}
		}

		// From: https://stackoverflow.com/questions/4483886/how-can-i-get-a-count-of-the-total-number-of-digits-in-a-number/51099524#51099524
		internal static int GetNumberOfDigits(this long n)
		{
			if (n >= 0)
			{
				if (n < 10L) return 1;
				if (n < 100L) return 2;
				if (n < 1000L) return 3;
				if (n < 10000L) return 4;
				if (n < 100000L) return 5;
				if (n < 1000000L) return 6;
				if (n < 10000000L) return 7;
				if (n < 100000000L) return 8;
				if (n < 1000000000L) return 9;
				if (n < 10000000000L) return 10;
				if (n < 100000000000L) return 11;
				if (n < 1000000000000L) return 12;
				if (n < 10000000000000L) return 13;
				if (n < 100000000000000L) return 14;
				if (n < 1000000000000000L) return 15;
				if (n < 10000000000000000L) return 16;
				if (n < 100000000000000000L) return 17;
				if (n < 1000000000000000000L) return 18;
				return 19;
			}
			else
			{
				if (n > -10L) return 2;
				if (n > -100L) return 3;
				if (n > -1000L) return 4;
				if (n > -10000L) return 5;
				if (n > -100000L) return 6;
				if (n > -1000000L) return 7;
				if (n > -10000000L) return 8;
				if (n > -100000000L) return 9;
				if (n > -1000000000L) return 10;
				if (n > -10000000000L) return 11;
				if (n > -100000000000L) return 12;
				if (n > -1000000000000L) return 13;
				if (n > -10000000000000L) return 14;
				if (n > -100000000000000L) return 15;
				if (n > -1000000000000000L) return 16;
				if (n > -10000000000000000L) return 17;
				if (n > -100000000000000000L) return 18;
				if (n > -1000000000000000000L) return 19;
				return 20;
			}
		}

		private static async Task<JsonElement> ParseZoomResponseAsync(this HttpContent responseFromZoomApi, CancellationToken cancellationToken = default)
		{
			var responseContent = await responseFromZoomApi.ReadAsStringAsync(null, cancellationToken).ConfigureAwait(false);
			if (string.IsNullOrEmpty(responseContent)) return default; // FYI: the 'ValueKind' property of the default JsonElement is JsonValueKind.Undefined

			try
			{
				// Attempt to parse the response with the assumption that JSON is well-formed
				// If the JSON is malformed, a JsonException will be thrown
				return JsonDocument.Parse(responseContent).RootElement;
			}
			catch (JsonException)
			{
				/*
					Sometimes the error message is malformed due to the presence of double quotes that are not properly escaped.
					See: https://devforum.zoom.us/t/list-events-endpoint-returns-invalid-json-in-the-payload/115792 for more info.
					One instance where this problem was observed is when retrieving the list of events without having the necessary permissions to do so.
					The result is the following response with unescaped double-quotes in the error message:
					{
						"code": 104,
						"message": "Invalid access token, does not contain scopes:["zoom_events_basic:read","zoom_events_basic:read:admin"]"
					}
				*/

#if NET7_0_OR_GREATER
				var matches = ErrorMessageRegex().Match(responseContent);
#else
				var matches = ErrorMessageRegex.Match(responseContent);
#endif
				if (matches.Groups.Count != 4) throw;

				var prefix = matches.Groups[1].Value;
				var message = matches.Groups[2].Value;
				var postfix = matches.Groups[3].Value;
				if (string.IsNullOrEmpty(message)) throw;

#if NET7_0_OR_GREATER
				var escapedMessage = UnescapedQuoteRegex().Replace(message, "\\\"");
#else
				var escapedMessage = UnescapedQuoteRegex.Replace(message, "\\\"");
#endif

				var result = $"{prefix}{escapedMessage}{postfix}";
				return JsonDocument.Parse(result).RootElement;
			}
		}

		/// <summary>Asynchronously converts the JSON encoded content and convert it to an object of the desired type.</summary>
		/// <typeparam name="T">The response model to deserialize into.</typeparam>
		/// <param name="httpContent">The content.</param>
		/// <param name="propertyName">The name of the JSON property (or null if not applicable) where the desired data is stored.</param>
		/// <param name="throwIfPropertyIsMissing">Indicates if an exception should be thrown when the specified JSON property is missing from the response.</param>
		/// <param name="options">Options to control behavior Converter during parsing.</param>
		/// <param name="cancellationToken">The cancellation token.</param>
		/// <returns>Returns the strongly typed object.</returns>
		/// <exception cref="ApiException">An error occurred processing the response.</exception>
		private static async Task<T> AsObject<T>(this HttpContent httpContent, string propertyName = null, bool throwIfPropertyIsMissing = true, JsonSerializerOptions options = null, CancellationToken cancellationToken = default)
		{
			var responseContent = await httpContent.ReadAsStringAsync(null, cancellationToken).ConfigureAwait(false);

			if (string.IsNullOrEmpty(propertyName))
			{
				return JsonSerializer.Deserialize<T>(responseContent, options ?? JsonFormatter.DefaultDeserializerOptions);
			}

			var jsonDoc = JsonDocument.Parse(responseContent, default);
			if (jsonDoc.RootElement.TryGetProperty(propertyName, out JsonElement property))
			{
				return property.ToObject<T>(options);
			}
			else if (throwIfPropertyIsMissing)
			{
				throw new ArgumentException($"The response does not contain a field called '{propertyName}'", nameof(propertyName));
			}
			else
			{
				return default;
			}
		}

		/// <summary>Get a JSON representation of the response.</summary>
		/// <param name="httpContent">The content.</param>
		/// <param name="propertyName">The name of the JSON property (or null if not applicable) where the desired data is stored.</param>
		/// <param name="throwIfPropertyIsMissing">Indicates if an exception should be thrown when the specified JSON property is missing from the response.</param>
		/// <param name="cancellationToken">The cancellation token.</param>
		/// <returns>Returns the response body, or a JsonElement with its 'ValueKind' set to 'Undefined' if the response has no body.</returns>
		/// <exception cref="ApiException">An error occurred processing the response.</exception>
		private static async Task<JsonElement> AsJson(this HttpContent httpContent, string propertyName = null, bool throwIfPropertyIsMissing = true, CancellationToken cancellationToken = default)
		{
			var jsonResponse = await httpContent.ParseZoomResponseAsync(cancellationToken).ConfigureAwait(false);

			if (string.IsNullOrEmpty(propertyName))
			{
				return jsonResponse;
			}

			if (jsonResponse.ValueKind != JsonValueKind.Object)
			{
				throw new Exception("The response from the Zoom API does not contain a valid JSON string");
			}
			else if (jsonResponse.TryGetProperty(propertyName, out JsonElement property))
			{
				// Return the property element directly to avoid allocating an intermediate string and reparsing it.
				return property;
			}
			else if (throwIfPropertyIsMissing)
			{
				throw new ArgumentException($"The response does not contain a field called '{propertyName}'", nameof(propertyName));
			}
			else
			{
				return default;
			}
		}

		/// <summary>Asynchronously retrieve the JSON encoded content and convert it to a 'PaginatedResponse' object.</summary>
		/// <typeparam name="T">The response model to deserialize into.</typeparam>
		/// <param name="httpContent">The content.</param>
		/// <param name="propertyName">The name of the JSON property (or null if not applicable) where the desired data is stored.</param>
		/// <param name="options">Options to control behavior Converter during parsing.</param>
		/// <param name="cancellationToken">The cancellation token.</param>
		/// <returns>Returns the response body, or <c>null</c> if the response has no body.</returns>
		/// <exception cref="ApiException">An error occurred processing the response.</exception>
		private static async Task<PaginatedResponse<T>> AsPaginatedResponse<T>(this HttpContent httpContent, string propertyName, JsonSerializerOptions options = null, CancellationToken cancellationToken = default)
		{
			// Get the content as a JSON element
			var rootElement = await httpContent.AsJson(null, false, cancellationToken).ConfigureAwait(false);

			// Get the various metadata properties
			var pageCount = rootElement.GetPropertyValue("page_count", 0);
			var pageNumber = rootElement.GetPropertyValue("page_number", 0);
			var recordsPerPage = rootElement.GetPropertyValue("page_size", 0);
			var totalRecords = rootElement.GetPropertyValue("total_records", (int?)null);

			// Get the property that holds the records
			var jsonProperty = rootElement.GetProperty(propertyName, false);

			// Make sure the desired property is present. It's ok if the property is missing when there are no records.
			if (!jsonProperty.HasValue && totalRecords is > 0)
			{
				throw new ArgumentException($"The response does not contain a field called '{propertyName}'", nameof(propertyName));
			}

			var result = new PaginatedResponse<T>()
			{
				PageCount = pageCount,
				PageNumber = pageNumber,
				RecordsPerPage = recordsPerPage,
				Records = (jsonProperty.HasValue ? jsonProperty.Value.ToObject<T[]>(options) : []) ?? []
			};
			if (totalRecords.HasValue) result.TotalRecords = totalRecords.Value;

			return result;
		}

		/// <summary>Asynchronously retrieve the JSON encoded content and convert it to a 'PaginatedResponseWithToken' object.</summary>
		/// <typeparam name="T">The response model to deserialize into.</typeparam>
		/// <param name="httpContent">The content.</param>
		/// <param name="propertyName">The name of the JSON property (or null if not applicable) where the desired data is stored.</param>
		/// <param name="options">Options to control behavior Converter during parsing.</param>
		/// <param name="cancellationToken">The cancellation token.</param>
		/// <returns>Returns the response body, or <c>null</c> if the response has no body.</returns>
		/// <exception cref="ApiException">An error occurred processing the response.</exception>
		private static async Task<PaginatedResponseWithToken<T>> AsPaginatedResponseWithToken<T>(this HttpContent httpContent, string propertyName, JsonSerializerOptions options = null, CancellationToken cancellationToken = default)
		{
			// Get the content as a JSON element
			var rootElement = await httpContent.AsJson(null, false, cancellationToken).ConfigureAwait(false);

			// Get the various metadata properties
			var nextPageToken = rootElement.GetPropertyValue("next_page_token", string.Empty);
			var recordsPerPage = rootElement.GetPropertyValue("page_size", 0);
			var totalRecords = rootElement.GetPropertyValue("total_records", (int?)null);

			// Get the property that holds the records
			var jsonProperty = rootElement.GetProperty(propertyName, false);

			// Make sure the desired property is present. It's ok if the property is missing when there are no records.
			if (!jsonProperty.HasValue && totalRecords is > 0)
			{
				throw new ArgumentException($"The response does not contain a field called '{propertyName}'", nameof(propertyName));
			}

			var result = new PaginatedResponseWithToken<T>()
			{
				NextPageToken = nextPageToken,
				RecordsPerPage = recordsPerPage,
				Records = (jsonProperty.HasValue ? jsonProperty.Value.ToObject<T[]>(options) : []) ?? []
			};
			if (totalRecords.HasValue) result.TotalRecords = totalRecords.Value;

			return result;
		}

		/// <summary>Asynchronously retrieve the JSON encoded content and convert it to a 'PaginatedResponseWithToken' object.</summary>
		/// <typeparam name="T">The response model to deserialize into.</typeparam>
		/// <param name="httpContent">The content.</param>
		/// <param name="propertyName">The name of the JSON property (or null if not applicable) where the desired data is stored.</param>
		/// <param name="options">Options to control behavior Converter during parsing.</param>
		/// <param name="cancellationToken">The cancellation token.</param>
		/// <returns>Returns the response body, or <c>null</c> if the response has no body.</returns>
		/// <exception cref="ApiException">An error occurred processing the response.</exception>
		private static async Task<PaginatedResponseWithTokenAndDateRange<T>> AsPaginatedResponseWithTokenAndDateRange<T>(this HttpContent httpContent, string propertyName, JsonSerializerOptions options = null, CancellationToken cancellationToken = default)
		{
			// Get the content as a JSON element
			var rootElement = await httpContent.AsJson(null, false, cancellationToken).ConfigureAwait(false);

			// Get the various metadata properties
			var from = DateOnly.FromDateTime(DateTime.Parse(rootElement.GetPropertyValue("from", string.Empty)));
			var to = DateOnly.FromDateTime(DateTime.Parse(rootElement.GetPropertyValue("to", string.Empty)));
			var nextPageToken = rootElement.GetPropertyValue("next_page_token", string.Empty);
			var recordsPerPage = rootElement.GetPropertyValue("page_size", 0);
			var totalRecords = rootElement.GetPropertyValue("total_records", (int?)null);

			// Get the property that holds the records
			var jsonProperty = rootElement.GetProperty(propertyName, false);

			// Make sure the desired property is present. It's ok if the property is missing when there are no records.
			if (!jsonProperty.HasValue && totalRecords is > 0)
			{
				throw new ArgumentException($"The response does not contain a field called '{propertyName}'", nameof(propertyName));
			}

			var result = new PaginatedResponseWithTokenAndDateRange<T>()
			{
				From = from,
				To = to,
				NextPageToken = nextPageToken,
				RecordsPerPage = recordsPerPage,
				Records = (jsonProperty.HasValue ? jsonProperty.Value.ToObject<T[]>(options) : []) ?? []
			};
			if (totalRecords.HasValue) result.TotalRecords = totalRecords.Value;

			return result;
		}

		private static async Task<PaginatedSyncResponse<T>> AsPaginatedSyncResponse<T>(this HttpContent httpContent, string propertyName, JsonSerializerOptions options = null, CancellationToken cancellationToken = default)
		{
			// Get the content as a JSON element
			var rootElement = await httpContent.AsJson(null, false, cancellationToken).ConfigureAwait(false);

			// Get the various metadata properties
			var syncToken = rootElement.GetPropertyValue("sync_token", string.Empty);

			// Get the property that holds the records
			var jsonProperty = rootElement.GetProperty(propertyName, false);

			// Make sure the desired property is present.
			if (!jsonProperty.HasValue)
			{
				throw new ArgumentException($"The response does not contain a field called '{propertyName}'", nameof(propertyName));
			}

			var result = new PaginatedSyncResponse<T>()
			{
				SyncToken = syncToken,
				Records = (jsonProperty.HasValue ? jsonProperty.Value.ToObject<T[]>(options) : []) ?? []
			};

			return result;
		}

		private static T GetPropertyValue<T>(this JsonElement element, string[] paths, T defaultValue, bool throwIfMissing, char splitChar = '/')
		{
			JsonElement? property = null;

			foreach (var path in paths)
			{
				property = element.GetProperty(path, false, splitChar);
				if (property.HasValue) break;
			}

			if (!property.HasValue)
			{
				if (throwIfMissing) throw new Exception($"Unable to find {string.Join(" or ", paths)} in the Json document");
				else return defaultValue;
			}

			var typeOfT = typeof(T);

			if (typeOfT.Namespace == "ZoomNet.Models")
			{
				return property.Value.ToObject<T>();
			}

			if (typeOfT.IsEnum)
			{
				return property.Value.ValueKind switch
				{
					JsonValueKind.String => (T)Enum.Parse(typeof(T), property.Value.GetString()),
					JsonValueKind.Number => (T)Enum.ToObject(typeof(T), property.Value.GetInt16()),
					_ => throw new ArgumentException($"Unable to convert a {property.Value.ValueKind} into a {typeof(T).FullName}", nameof(T)),
				};
			}

			if (typeOfT.IsNullableType())
			{
				if (property.Value.ValueKind == JsonValueKind.Null) return (T)default;

				var underlyingType = Nullable.GetUnderlyingType(typeOfT);
				var getElementValue = typeof(Internal)
					.GetMethod(nameof(GetElementValue), BindingFlags.Static | BindingFlags.NonPublic)
					.MakeGenericMethod(underlyingType);

				return (T)getElementValue.Invoke(null, [property.Value]);
			}

			if (typeOfT.IsArray)
			{
				if (property.Value.ValueKind == JsonValueKind.Null) return (T)default;

				var elementType = typeOfT.GetElementType();
				var getElementValue = typeof(Internal)
					.GetMethod(nameof(GetElementValue), BindingFlags.Static | BindingFlags.NonPublic)
					.MakeGenericMethod(elementType);

				var elementValues = property.Value.EnumerateArray()
					.Select(arrayElement => getElementValue.Invoke(null, [arrayElement]))
					.ToArray();

				var resultArray = Array.CreateInstance(elementType, elementValues.Length);
				for (int i = 0; i < elementValues.Length; i++)
				{
					resultArray.SetValue(elementValues[i], i);
				}

				return (T)Convert.ChangeType(resultArray, typeof(T));
			}

			return property.Value.GetElementValue<T>();
		}

		private static T GetElementValue<T>(this JsonElement element)
		{
			var typeOfT = typeof(T);

			if (element.ValueKind == JsonValueKind.Null)
			{
				return typeOfT.IsNullableType()
					? (T)default
					: throw new Exception($"JSON contains a null value but {typeOfT.FullName} is not nullable");
			}

			return typeOfT switch
			{
				Type boolType when boolType == typeof(bool) => (T)(object)element.GetBoolean(),
				Type strType when strType == typeof(string) => (T)(object)element.GetString(),
				Type bytesType when bytesType == typeof(byte[]) => (T)(object)element.GetBytesFromBase64(),
				Type sbyteType when sbyteType == typeof(sbyte) => (T)(object)element.GetSByte(),
				Type byteType when byteType == typeof(byte) => (T)(object)element.GetByte(),
				Type shortType when shortType == typeof(short) => (T)(object)element.GetInt16(),
				Type ushortType when ushortType == typeof(ushort) => (T)(object)element.GetUInt16(),
				Type intType when intType == typeof(int) => (T)(object)element.GetInt32(),
				Type uintType when uintType == typeof(uint) => (T)(object)element.GetUInt32(),
				Type longType when longType == typeof(long) => (T)(object)element.GetInt64(),
				Type ulongType when ulongType == typeof(ulong) => (T)(object)element.GetUInt64(),
				Type doubleType when doubleType == typeof(double) => (T)(object)element.GetDouble(),
				Type floatType when floatType == typeof(float) => (T)(object)element.GetSingle(),
				Type decimalType when decimalType == typeof(decimal) => (T)(object)element.GetDecimal(),
				Type datetimeType when datetimeType == typeof(DateTime) => (T)(object)element.GetDateTime(),
				Type offsetType when offsetType == typeof(DateTimeOffset) => (T)(object)element.GetDateTimeOffset(),
				Type guidType when guidType == typeof(Guid) => (T)(object)element.GetGuid(),
				_ => throw new ArgumentException($"Unsable to map {typeOfT.FullName} to a corresponding JSON type", nameof(T)),
			};
		}

#if NET7_0_OR_GREATER
		[GeneratedRegex(@"(.*?)(?<=""message"":"")(.*?)(?=""})(.*?$)", RegexOptions.Singleline)]
		private static partial Regex ErrorMessageRegex();

		[GeneratedRegex(@"(?<!\\)""", RegexOptions.None)]
		private static partial Regex UnescapedQuoteRegex();
#else
		private static readonly Regex ErrorMessageRegex = new(@"(.*?)(?<=""message"":"")(.*?)(?=""})(.*?$)", RegexOptions.Compiled | RegexOptions.Singleline);
		private static readonly Regex UnescapedQuoteRegex = new(@"(?<!\\)""", RegexOptions.Compiled);
#endif
	}
}
