using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using ZoomNet.Models;

namespace ZoomNet.IntegrationTests.Tests
{
	public class Users : IIntegrationTest
	{
		public async Task RunAsync(User myUser, string[] myPermissions, IZoomClient client, TextWriter log, CancellationToken cancellationToken)
		{
			await log.WriteLineAsync("\n***** USERS *****\n", cancellationToken).ConfigureAwait(false);

			// UPDATE CUSTOM ATTRIBUTES
			await client.Users.UpdateAsync(myUser.Id,
				customAttributes: new List<CustomAttribute> { new CustomAttribute { Key = "TestKey1", Name = "TestName1", Value = "TestValue1" } },
				cancellationToken: cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync("My user custom attributes were updated", cancellationToken).ConfigureAwait(false);
			await Task.Delay(500, cancellationToken).ConfigureAwait(false);

			// UPDATE MY USER
			await client.Users.UpdateAsync(myUser.Id,
				company: "My Company",
				department: "Accounting",
				jobTitle: "CFO",
				location: "3rd floor",
				manager: "Bob",
				phoneNumbers: new[]
				{
					new PhoneNumber { Country = Country.Canada, CountryCode = "+1", Number = "555-555-1234", Type = PhoneType.Office  },
					new PhoneNumber { Country = Country.United_States_of_America, CountryCode = "+1", Number = "555-666-1234"  }
				},
				cancellationToken: cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync("My user was updated", cancellationToken).ConfigureAwait(false);
			await Task.Delay(500, cancellationToken).ConfigureAwait(false);

			// GET MY ASSISTANTS
			var myAssistants = await client.Users.GetAssistantsAsync(myUser.Id, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"My user has {myAssistants.Length} assistants", cancellationToken).ConfigureAwait(false);
			await Task.Delay(500, cancellationToken).ConfigureAwait(false);

			// GET MY SCHEDULERS
			var mySchedulers = await client.Users.GetSchedulersAsync(myUser.Id, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"My user has {mySchedulers.Length} schedulers", cancellationToken).ConfigureAwait(false);
			await Task.Delay(500, cancellationToken).ConfigureAwait(false);

			// GET MY SETTINGS
			var mySettings = await client.Users.GetSettingsAsync(myUser.Id, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync("My settings retrieved", cancellationToken).ConfigureAwait(false);
			await Task.Delay(500, cancellationToken).ConfigureAwait(false);

			var myMeetingAuthSettings = await client.Users.GetMeetingAuthenticationSettingsAsync(myUser.Id, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync("My meeting settings retrieved", cancellationToken).ConfigureAwait(false);
			await Task.Delay(500, cancellationToken).ConfigureAwait(false);

			var myRecordingAuthSettings = await client.Users.GetRecordingAuthenticationSettingsAsync(myUser.Id, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync("My recording authentication settings retrieved", cancellationToken).ConfigureAwait(false);
			await Task.Delay(500, cancellationToken).ConfigureAwait(false);
		}
	}
}
