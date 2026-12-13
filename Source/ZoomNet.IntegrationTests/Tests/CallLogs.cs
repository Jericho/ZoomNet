using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using ZoomNet.Models;

namespace ZoomNet.IntegrationTests.Tests
{
#pragma warning disable CS0618 // Type or member is obsolete
	public class CallLogs : IIntegrationTest
	{
		public async Task RunAsync(User myUser, string[] myPermissions, IZoomClient client, TextWriter log, CancellationToken cancellationToken)
		{
			await log.WriteLineAsync("\n***** CALL LOGS *****\n", cancellationToken).ConfigureAwait(false);

			var now = DateTime.UtcNow;
			var from = DateOnly.FromDateTime(now.Subtract(TimeSpan.FromDays(30)));
			var to = DateOnly.FromDateTime(now);

			// GET USER'S CALL LOGS
			var allCallLogs = await client.CallLogs.GetAsync(myUser.Email, from, to, CallLogType.All, null, 100, null, cancellationToken);
			var missedCalllogs = await client.CallLogs.GetAsync(myUser.Email, from, to, CallLogType.Missed, null, 100, null, cancellationToken);
			await log.WriteLineAsync($"All call Logs: {allCallLogs.Records.Length}. Missed call logs: {missedCalllogs.Records.Length}", cancellationToken).ConfigureAwait(false);
		}
	}
#pragma warning restore CS0618 // Type or member is obsolete
}
