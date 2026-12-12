using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using ZoomNet.Models;

namespace ZoomNet.IntegrationTests.Tests
{
	public class Billing : IIntegrationTest
	{
		public async Task RunAsync(User myUser, string[] myPermissions, IZoomClient client, TextWriter log, CancellationToken cancellationToken)
		{
			await log.WriteLineAsync("\n***** BILLING *****\n", cancellationToken).ConfigureAwait(false);

			// UPDATE BILLING INFO
			// For some reason, neither of these calls work. The response from Zoom is: "Account does not exist"
			//await client.Billing.UpdateInfoAsync("me", firstName: "This is a test", lastName: "Test", cancellationToken: cancellationToken).ConfigureAwait(false);
			//await client.Billing.UpdateInfoAsync(myUser.AccountId, firstName: "This is a test", lastName: "Test", cancellationToken: cancellationToken).ConfigureAwait(false);

			// GET BILLING INFO
			var billingInfo = await client.Billing.GetInfoAsync("me", cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"The billing contact is: {billingInfo.FirstName} {billingInfo.LastName}", cancellationToken).ConfigureAwait(false);

			// GET PLAN USAGE
			var planUsage = await client.Billing.GetPlanUsageAsync("me", cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Your base plan type is: {planUsage.BasePlan.Type}", cancellationToken).ConfigureAwait(false);

			// GET INVOICES
			var now = DateTime.UtcNow;
			var from = DateOnly.FromDateTime(now.AddYears(-1));
			var to = DateOnly.FromDateTime(now);

			var invoices = await client.Billing.GetInvoicesAsync("me", from, to, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"{invoices.Length} invoices were issued in the last year.", cancellationToken).ConfigureAwait(false);
		}
	}
}
