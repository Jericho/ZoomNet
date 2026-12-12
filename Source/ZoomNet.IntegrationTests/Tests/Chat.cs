using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ZoomNet.Models;

namespace ZoomNet.IntegrationTests.Tests
{
	public class Chat : IIntegrationTest
	{
		public async Task RunAsync(User myUser, string[] myPermissions, IZoomClient client, TextWriter log, CancellationToken cancellationToken)
		{
			await log.WriteLineAsync("\n***** ACCOUNT CHAT CHANNELS *****\n", cancellationToken).ConfigureAwait(false);

			// GET THE CHANNELS FOR THIS USER
			var paginatedChannels = await client.Chat.GetAccountChannelsForUserAsync(myUser.Id, 100, null, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"There are {paginatedChannels.TotalRecords} account channels for user {myUser.Id}", cancellationToken).ConfigureAwait(false);

			// CLEANUP PREVIOUS INTEGRATION TESTS THAT MIGHT HAVE BEEN INTERRUPTED BEFORE THEY HAD TIME TO CLEANUP AFTER THEMSELVES
			var cleanUpTasks = paginatedChannels.Records
				.Where(m => m.Name.StartsWith("ZoomNet Integration Testing:"))
				.Select(async oldChannel =>
				{
					await client.Chat.DeleteAccountChannelAsync(myUser.Id, oldChannel.Id, cancellationToken).ConfigureAwait(false);
					await log.WriteLineAsync($"Channel {oldChannel.Id} deleted", cancellationToken).ConfigureAwait(false);
					await Task.Delay(1000, cancellationToken).ConfigureAwait(false);    // Brief pause to ensure Zoom has time to catch up
				});
			await Task.WhenAll(cleanUpTasks).ConfigureAwait(false);

			var paginatedEmojis = await client.Chat.GetCustomEmojisAsync(100, null, cancellationToken).ConfigureAwait(false);
			cleanUpTasks = paginatedEmojis.Records
				.Where(m => m.Name.StartsWith("ZoomnetIntegrationTesting"))
				.Select(async oldEmoji =>
				{
					await client.Chat.DeleteCustomEmojiAsync(oldEmoji.Id, cancellationToken).ConfigureAwait(false);
					await log.WriteLineAsync($"Emoji {oldEmoji.Id} deleted", cancellationToken).ConfigureAwait(false);
					await Task.Delay(1000, cancellationToken).ConfigureAwait(false);    // Brief pause to ensure Zoom has time to catch up
				});
			await Task.WhenAll(cleanUpTasks).ConfigureAwait(false);

			// CREATE A NEW CHANNEL
			var channel = await client.Chat.CreateAccountChannelAsync(myUser.Id, "ZoomNet Integration Testing: new channel", ChatChannelType.Public, null, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Account channel \"{channel.Name}\" created (Id={channel.Id}", cancellationToken).ConfigureAwait(false);

			// RETRIEVE THE CHANNEL
			channel = await client.Chat.GetAccountChannelAsync(myUser.Id, channel.Id, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Account channel \"{channel.Id}\" retrieved", cancellationToken).ConfigureAwait(false);

			// UPDATE THE CHANNEL
			await client.Chat.UpdateAccountChannelAsync(myUser.Id, channel.Id, "ZoomNet Integration Testing: updated channel", channel.Settings, channel.Type, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Account channel \"{channel.Id}\" updated", cancellationToken).ConfigureAwait(false);

			// RETRIEVE THE CHANNEL MEMBERS
			var paginatedMembers = await client.Chat.GetAccountChannelMembersAsync(myUser.Id, channel.Id, 10, null, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Account channel \"{channel.Id}\" has {paginatedMembers.TotalRecords} members", cancellationToken).ConfigureAwait(false);

			// PROMOTE MEMBER TO ADMIN
			var memberToPromoteEmail = paginatedMembers.Records.LastOrDefault().Email;
			var chatMemberPromotion = await client.Chat.PromoteMemberInAccountChannelByEmailAsync(myUser.Id, channel.Id, memberToPromoteEmail, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync("Member was promoted", cancellationToken).ConfigureAwait(false);

			// DEMOTE ADMIN TO MEMBER
			var memberIdToDemote = chatMemberPromotion.MemberIds.First();
			await client.Chat.DemoteAdminInAccountChannelByUserIdAsync(myUser.Id, channel.Id, memberIdToDemote, cancellationToken);
			await log.WriteLineAsync("Member was demoted", cancellationToken).ConfigureAwait(false);

			// MANAGE MENTION GROUPS
			var mentionGroupId1 = await client.Chat.CreateMentionGroupAsync(channel.Id, "ZoomNet Integration Testing: new", "This is a mention group for integration testing purposes", paginatedMembers.Records.Select(m => m.Id), cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Mention group \"{mentionGroupId1}\" created", cancellationToken).ConfigureAwait(false);

			var mentionGroupId2 = await client.Chat.CreateMentionGroupAsync(channel.Id, "IntegrationTesting", "Another mention group for integration testing purposes", paginatedMembers.Records.Select(m => m.Id), cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Mention group \"{mentionGroupId2}\" created", cancellationToken).ConfigureAwait(false);

			await client.Chat.UpdateMentionGroupAsync(channel.Id, mentionGroupId1, "ZoomNet Integration Testing: updated", "This is an updated mention group for integration testing purposes", cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Mention group \"{mentionGroupId1}\" updated", cancellationToken).ConfigureAwait(false);

			var mentionGroupMembers = await client.Chat.GetMentionGroupMembersAsync(channel.Id, mentionGroupId1, 100, null, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"There are {mentionGroupMembers.Records.Length} members in mention group \"{mentionGroupId1}\"", cancellationToken).ConfigureAwait(false);

			await mentionGroupMembers.Records.Select(m => m.Id).ForEachAsync(
				async memberId =>
				{
					await client.Chat.RemoveMemberFromMentionGroupAsync(channel.Id, mentionGroupId1, memberId, cancellationToken).ConfigureAwait(false);
				})
			.ConfigureAwait(false);
			await log.WriteLineAsync($"Removed all members from mention group \"{mentionGroupId1}\"", cancellationToken).ConfigureAwait(false);

			await client.Chat.AddMembersToMentionGroupAsync(channel.Id, mentionGroupId1, paginatedMembers.Records.Select(m => m.Id), cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Added {mentionGroupMembers.Records.Length} members to mention group \"{mentionGroupId1}\"", cancellationToken).ConfigureAwait(false);

			var mentionGoups = await client.Chat.GetAllMentionGroupsAsync(channel.Id, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Channel \"{channel.Id}\" has {mentionGoups.Length} mention groups", cancellationToken).ConfigureAwait(false);

			// EMOJI
			var (emojiFileStream, emojiFileName) = Utils.GetRandomImage(256);
			var emojiId = await client.Chat.AddCustomEmojiAsync("ZoomnetIntegrationTestingEmoji", emojiFileName, emojiFileStream, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Emoji \"{emojiId}\" added", cancellationToken).ConfigureAwait(false);

			var emojiList = await client.Chat.GetCustomEmojisAsync(100, null, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"There are {emojiList.TotalRecords} custom emojis", cancellationToken).ConfigureAwait(false);

			// SEND A MESSAGE TO THE CHANNEL
			var messageId = await client.Chat.SendMessageToChannelAsync(channel.Id, "This is a test from integration test", null, null, null, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Message \"{messageId}\" sent", cancellationToken).ConfigureAwait(false);
			await Task.Delay(1000, cancellationToken).ConfigureAwait(false); // Allow the Zoom system to process this message and avoid subsequent "message doesn't exist" error messages

			// UPDATE THE MESSAGE
			await client.Chat.UpdateMessageToChannelAsync(messageId, channel.Id, "This is an updated message from integration testing.\nThis message contains simple text.", null, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Message \"{messageId}\" updated", cancellationToken).ConfigureAwait(false);

			// REPLY TO THE MESSAGE
			messageId = await client.Chat.SendMessageToChannelAsync(channel.Id, "This is a reply to the message.", messageId, null, null, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Reply \"{messageId}\" sent", cancellationToken).ConfigureAwait(false);
			await Task.Delay(1000, cancellationToken).ConfigureAwait(false); // Allow the Zoom system to process this message and avoid subsequent "message doesn't exist" error messages

			// SEND A FILE TO THE CHANNEL
			var (fileStream, fileName) = Utils.GetRandomImage();
			var sentFileId = await client.Chat.SendFileAsync(null, "me", null, channel.Id, fileName, fileStream, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"File {sentFileId} sent", cancellationToken).ConfigureAwait(false);

			// UPLOAD A FILE
			(fileStream, fileName) = Utils.GetRandomImage();
			var uploadedFileId = await client.Chat.UploadFileAsync("me", fileName, fileStream, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"File {uploadedFileId} uploaded", cancellationToken).ConfigureAwait(false);

			// SEND A MESSAGE WITH ATTACHMENT
			(fileStream, fileName) = Utils.GetRandomImage();
			messageId = await client.Chat.SendMessageToChannelAsync(channel.Id, "This message has an attachment", null, new[] { uploadedFileId }, null, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Message \"{messageId}\" sent with attachment", cancellationToken).ConfigureAwait(false);
			await Task.Delay(1000, cancellationToken).ConfigureAwait(false); // Allow the Zoom system to process this message and avoid subsequent "message doesn't exist" error messages

			// RETRIEVE LIST OF MESSAGES
			var paginatedMessages = await client.Chat.GetMessagesToChannelAsync(channel.Id, 100, null, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"There are {paginatedMessages.TotalRecords} messages in channel \"{channel.Id}\"", cancellationToken).ConfigureAwait(false);

			// DELETE THE MESSAGE
			await client.Chat.DeleteMessageToChannelAsync(messageId, channel.Id, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Message \"{messageId}\" deleted", cancellationToken).ConfigureAwait(false);

			// DELETE THE MENTION GROUPS
			await client.Chat.DeleteMentionGroupAsync(channel.Id, mentionGroupId1, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Mention group \"{mentionGroupId1}\" deleted", cancellationToken).ConfigureAwait(false);
			await client.Chat.DeleteMentionGroupAsync(channel.Id, mentionGroupId2, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Mention group \"{mentionGroupId2}\" deleted", cancellationToken).ConfigureAwait(false);

			// ARCHIVE THE CHANNEL
			await client.Chat.ArchiveChannelsAsync(new[] { channel.Id }, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Account channel \"{channel.Id}\" archived", cancellationToken).ConfigureAwait(false);

			// DELETE THE CHANNEL
			await client.Chat.DeleteAccountChannelAsync(myUser.Id, channel.Id, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Account channel \"{channel.Id}\" deleted", cancellationToken).ConfigureAwait(false);

			// DELETE THE CUSTOM EMOJI
			await client.Chat.DeleteCustomEmojiAsync(emojiId, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Emoji \"{emojiId}\" deleted", cancellationToken).ConfigureAwait(false);
		}
	}
}
