using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ZoomNet.Models;

namespace ZoomNet.IntegrationTests.Tests
{
	public class Rooms : IIntegrationTest
	{
		public async Task RunAsync(User myUser, string[] myPermissions, IZoomClient client, TextWriter log, CancellationToken cancellationToken)
		{
			await log.WriteLineAsync("\n***** ROOMS *****\n", cancellationToken).ConfigureAwait(false);

			// GET ALL THE ROOMS
			var paginatedRooms = await client.Rooms.GetAllAsync(null, null, 100, null, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"There are {paginatedRooms.Records.Length} rooms", cancellationToken).ConfigureAwait(false);

			// GET ALL THE TAGS
			var paginatedTags = await client.Rooms.GetAllTagsAsync(100, null, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"There are {paginatedTags.Records.Length} tags", cancellationToken).ConfigureAwait(false);

			// GET THE LOCATION STRUCTURE
			var currentStructure = await client.Rooms.GetLocationStructureAsync(cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Current location structure: {string.Join(", ", currentStructure.Select(s => s.ToEnumString()))}", cancellationToken).ConfigureAwait(false);

			// GET A DIGITAL SIGNAGE BACKGROUND IMAGE FOLDERS
			var paginatedBackgroundFolders = await client.Rooms.GetBackgroundImageFoldersAsync(100, null, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"There are {paginatedBackgroundFolders.Records.Length} background image folders", cancellationToken).ConfigureAwait(false);

			// GET A DIGITAL SIGNAGE PLAYLISTS
			var paginatedPlaylists = await client.Rooms.GetDigitalSignageContentPlaylistsAsync(100, null, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"There are {paginatedPlaylists.Records.Length} playlists", cancellationToken).ConfigureAwait(false);

			// GET ALL THE CALENDAR SERVICES
			var paginatedCalendarServices = await client.Rooms.GetCalendarServicesAsync(cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"There are {paginatedCalendarServices.Records.Length} calendar services", cancellationToken).ConfigureAwait(false);

			// CLEANUP PREVIOUS INTEGRATION TESTS THAT MIGHT HAVE BEEN INTERRUPTED BEFORE THEY HAD TIME TO CLEANUP AFTER THEMSELVES
			var cleanUpTasks = paginatedTags.Records
				.Where(r => r.Name.StartsWith("ZoomNet Integration Testing:", StringComparison.OrdinalIgnoreCase))
				.Select(async oldTag =>
				{
					await client.Rooms.DeleteTagAsync(oldTag.Id, cancellationToken).ConfigureAwait(false);
					await log.WriteLineAsync($"Tag {oldTag.Id} deleted", cancellationToken).ConfigureAwait(false);
					await Task.Delay(250, cancellationToken).ConfigureAwait(false);    // Brief pause to ensure Zoom has time to catch up
				});
			await Task.WhenAll(cleanUpTasks).ConfigureAwait(false);

			cleanUpTasks = paginatedBackgroundFolders.Records
				.Where(r => r.Name.StartsWith("ZoomNet Integration Testing:", StringComparison.OrdinalIgnoreCase))
				.Select(async oldFolder =>
				{
					await client.Rooms.DeleteBackgroundImageFolderAsync(oldFolder.Id, cancellationToken).ConfigureAwait(false);
					await log.WriteLineAsync($"Background image folder {oldFolder.Id} deleted", cancellationToken).ConfigureAwait(false);
					await Task.Delay(250, cancellationToken).ConfigureAwait(false);    // Brief pause to ensure Zoom has time to catch up
				});
			await Task.WhenAll(cleanUpTasks).ConfigureAwait(false);

			cleanUpTasks = paginatedPlaylists.Records
				.Where(r => r.Name.StartsWith("ZoomNet Integration Testing:", StringComparison.OrdinalIgnoreCase))
				.Select(async oldPlaylist =>
				{
					await client.Rooms.DeleteDigitalSignageContentPlaylistAsync(oldPlaylist.Id, cancellationToken).ConfigureAwait(false);
					await log.WriteLineAsync($"Digital signage content playlist {oldPlaylist.Id} deleted", cancellationToken).ConfigureAwait(false);
					await Task.Delay(250, cancellationToken).ConfigureAwait(false);    // Brief pause to ensure Zoom has time to catch up
				});
			await Task.WhenAll(cleanUpTasks).ConfigureAwait(false);

			// Clean up rooms before locations is important because Zoom won't let you delete a location if there are rooms assigned to it.
			// To make matters worse, the error message returned from the API when you attempt to delete a location with a room assigned to
			// it is "Access restricted" which is not helpful and, in my opinion, misleading.
			cleanUpTasks = paginatedRooms.Records
				.Where(r => r.Name.StartsWith("ZoomNet Integration Testing:", StringComparison.OrdinalIgnoreCase))
				.Select(async oldRoom =>
				{
					await client.Rooms.DeleteAsync(oldRoom.Id, cancellationToken).ConfigureAwait(false);
					await log.WriteLineAsync($"Room {oldRoom.Id} deleted", cancellationToken).ConfigureAwait(false);
					await Task.Delay(250, cancellationToken).ConfigureAwait(false);    // Brief pause to ensure Zoom has time to catch up
				});
			await Task.WhenAll(cleanUpTasks).ConfigureAwait(false);

			await CleanUpAllLocations(client, log, cancellationToken).ConfigureAwait(false);

			// ZOOM ROOM ACCOUNT PROFILE
			var accountProfile = await client.Rooms.GetAccountProfileAsync(cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync("Account profile retrieved", cancellationToken).ConfigureAwait(false);

			await client.Rooms.UpdateAccountProfileAsync(supportPhone: "555 111-2345", cancellationToken: cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync("Account profile updated", cancellationToken).ConfigureAwait(false);

			// ZOOM ROOM ACCOUNT SETTINGS
			var accountMeetingSettings = await client.Rooms.GetAccountMeetingSettingsAsync(cancellationToken).ConfigureAwait(false);
			var accountAlertSettings = await client.Rooms.GetAccountAlertSettingsAsync(cancellationToken).ConfigureAwait(false);
			var accountSignageSettings = await client.Rooms.GetAccountSignageSettingsAsync(cancellationToken).ConfigureAwait(false);
			var accountSchedulingDisplaySettings = await client.Rooms.GetAccountSchedulingDisplaySettingsAsync(cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync("Account settings retrieved", cancellationToken).ConfigureAwait(false);

			// CREATE A LOCATION HIERARCHY
			var desiredStructure = currentStructure
				.Union(new[] { RoomLocationType.Building, RoomLocationType.Floor })
				.Distinct()
				.ToArray();

			if (currentStructure.Length != desiredStructure.Length)
			{
				await client.Rooms.UpdateLocationStructureAsync(desiredStructure, cancellationToken).ConfigureAwait(false);
				await log.WriteLineAsync("Added 'Building' and/or 'Floor' to the location structure", cancellationToken).ConfigureAwait(false);

				currentStructure = await client.Rooms.GetLocationStructureAsync(cancellationToken).ConfigureAwait(false);
			}

			var parentId = myUser.AccountId;
			if (currentStructure.Contains(RoomLocationType.Country))
			{
				var country = await client.Rooms.CreateLocationAsync("ZoomNet Integration Testing: Country", parentId, cancellationToken).ConfigureAwait(false);
				parentId = country.Id;
				await log.WriteLineAsync("Added a country to the location structure", cancellationToken).ConfigureAwait(false);
			}

			if (currentStructure.Contains(RoomLocationType.State))
			{
				var state = await client.Rooms.CreateLocationAsync("ZoomNet Integration Testing: State", parentId, cancellationToken).ConfigureAwait(false);
				parentId = state.Id;
				await log.WriteLineAsync("Added a state to the location structure", cancellationToken).ConfigureAwait(false);
			}

			if (currentStructure.Contains(RoomLocationType.Campus))
			{
				var campus = await client.Rooms.CreateLocationAsync("ZoomNet Integration Testing: Campus", parentId, cancellationToken).ConfigureAwait(false);
				parentId = campus.Id;
				await log.WriteLineAsync("Added a campus to the location structure", cancellationToken).ConfigureAwait(false);
			}

			var buildingA = await client.Rooms.CreateLocationAsync("ZoomNet Integration Testing: Building A", parentId, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync("Added a building to the location structure", cancellationToken).ConfigureAwait(false);

			var buildingB = await client.Rooms.CreateLocationAsync("ZoomNet Integration Testing: Building B", parentId, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync("Added a building to the location structure", cancellationToken).ConfigureAwait(false);

			var floorA1 = await client.Rooms.CreateLocationAsync("ZoomNet Integration Testing: Floor A-1", buildingA.Id, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync("Added a floor to the location structure", cancellationToken).ConfigureAwait(false);

			var floorA2 = await client.Rooms.CreateLocationAsync("ZoomNet Integration Testing: Floor A-2", buildingA.Id, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync("Added a floor to the location structure", cancellationToken).ConfigureAwait(false);

			var floorB1 = await client.Rooms.CreateLocationAsync("ZoomNet Integration Testing: Floor B-1", buildingB.Id, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync("Added a floor to the location structure", cancellationToken).ConfigureAwait(false);

			var floorB2 = await client.Rooms.CreateLocationAsync("ZoomNet Integration Testing: Floor B-2", buildingB.Id, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync("Added a floor to the location structure", cancellationToken).ConfigureAwait(false);

			await client.Rooms.MoveLocationASync(floorA2.Id, buildingB.Id, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync("Floor A2 has been moved to building B", cancellationToken).ConfigureAwait(false);

			await client.Rooms.UpdateLocationProfileAsync(
				locationId: buildingA.Id,
				address: "123 Main St.",
				description: "This building was created and updated for integration testing purposes",
				name: $"{buildingA.Name} (updated)",
				supportPhone: "555 555-9876",
				timezone: TimeZones.Asia_Bangkok,
				cancellationToken: cancellationToken).ConfigureAwait(false);
			await client.Rooms.UpdateLocationProfileAsync(
				locationId: floorA1.Id,
				description: "This floor was created and updated for integration testing purposes",
				name: $"{floorA1.Name} (updated)",
				cancellationToken: cancellationToken).ConfigureAwait(false);

			var locationMeetingSettings = await client.Rooms.GetLocationMeetingSettingsAsync(buildingA.Id, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync("Meeting settings for a location have been retrieved", cancellationToken).ConfigureAwait(false);

			var locationAlertSettings = await client.Rooms.GetLocationAlertSettingsAsync(buildingA.Id, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync("Alert settings for a location have been retrieved", cancellationToken).ConfigureAwait(false);

			var locationSignageSettings = await client.Rooms.GetLocationSignageSettingsAsync(buildingA.Id, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync("Signage settings for a location have been retrieved", cancellationToken).ConfigureAwait(false);

			var locationSchedulingDisplaySettings = await client.Rooms.GetLocationSchedulingDisplaySettingsAsync(buildingA.Id, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync("Scheduling display settings for a location have been retrieved", cancellationToken).ConfigureAwait(false);

			var tagId = await client.Rooms.CreateTagAsync("ZoomNet Integration Testing: Tag", "This is a test", cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync("A new room tag was created", cancellationToken).ConfigureAwait(false);

			await client.Rooms.UpdateTagAsync(tagId, "ZoomNet Integration Testing: UPDATED Tag", "This is still a test", cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync("Tag was updated", cancellationToken).ConfigureAwait(false);

			await client.Rooms.UpdateLocationProfileAsync(buildingA.Id, description: "This is a test", cancellationToken: cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync("Profile for a location has been updated", cancellationToken).ConfigureAwait(false);

			var profile = await client.Rooms.GetLocationProfileAsync(buildingA.Id, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync("Profile for a location has been retrieved", cancellationToken).ConfigureAwait(false);

			var room = await client.Rooms.CreateAsync("ZoomNet Integration Testing: Room", RoomType.Room, floorA1.Id, cancellationToken: cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync("A new room was created", cancellationToken).ConfigureAwait(false);

			await client.Rooms.MoveAsync(room.Id, floorB1.Id, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync("Room has been moved to a different location", cancellationToken).ConfigureAwait(false);

			var controllerUrl = await client.Rooms.GetVirtualControllerUrlAsync(room.Id, true, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"The controller URL is: {controllerUrl}", cancellationToken).ConfigureAwait(false);

			var deviceProfiles = await client.Rooms.GetDeviceProfilesAsync(room.Id, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"This room contains {deviceProfiles.Length} devices profiles", cancellationToken).ConfigureAwait(false);

			var devices = await client.Rooms.GetAllDevicesAsync(room.Id, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"There are {devices.Length} devices in the room", cancellationToken).ConfigureAwait(false);

			var roomSettings = await client.Rooms.GetSettingsAsync(room.Id, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync("General settings for a room have been retrieved", cancellationToken).ConfigureAwait(false);

			var roomAlertSettings = await client.Rooms.GetAlertSettingsAsync(room.Id, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync("Alert settings for a room have been retrieved", cancellationToken).ConfigureAwait(false);

			var roomSignageSettings = await client.Rooms.GetSignageSettingsAsync(room.Id, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync("Signage settings for a room have been retrieved", cancellationToken).ConfigureAwait(false);

			var roomSchedulingDisplaySettings = await client.Rooms.GetSchedulingDisplaySettingsAsync(room.Id, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync("Scheduling display settings for a room have been retrieved", cancellationToken).ConfigureAwait(false);

			/*
			await client.Rooms.GetDevicesInformationAsync(room.Id, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Retrieved devices information", cancellationToken).ConfigureAwait(false);

			await client.Rooms.CreateDeviceProfileAsync(room.Id, true, cancellationToken: cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync("A new device profile was created", cancellationToken).ConfigureAwait(false);
			*/

			await client.Rooms.AssignTagToRoom(room.Id, tagId, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync("Room tag has been assigned", cancellationToken).ConfigureAwait(false);

			paginatedTags = await client.Rooms.GetAllTagsAsync(100, null, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Tag {tagId} is assigned to {paginatedTags.Records.Single(t => t.Id == tagId).NumberOfRooms} room(s)", cancellationToken).ConfigureAwait(false);

			await client.Rooms.UnAssignTagFromRoom(room.Id, tagId, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync("Room tag has been removed from room", cancellationToken).ConfigureAwait(false);

			await client.Rooms.DeleteTagAsync(tagId, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync("Room tag has been deleted", cancellationToken).ConfigureAwait(false);

			await client.Rooms.DeleteAsync(room.Id, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync("Room has been deleted", cancellationToken).ConfigureAwait(false);

			var folderId = await client.Rooms.CreateDigitalSignageContentFolderAsync("ZoomNet Integration Testing: Folder", cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"A new digital signage content folder was created with ID: {folderId}", cancellationToken).ConfigureAwait(false);

			await client.Rooms.UpdateDigitalSignageContentFolderAsync(folderId, "ZoomNet Integration Testing: updated", cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Digital signage content folder with ID: {folderId} has been updated", cancellationToken).ConfigureAwait(false);

			var (fileStream, fileName) = Utils.GetRandomImage();
			var contentId = await client.Rooms.UploadDigitalSignageMediaAsync(fileName, fileStream, folderId, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"File {fileName} uploaded to folder with ID: {folderId}", cancellationToken).ConfigureAwait(false);

			await client.Rooms.UpdateDigitalSignageItemAsync(contentId, "ZoomNet Integration Testing: updated", cancellationToken: cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Digital signage content item with ID: {contentId} has been updated", cancellationToken).ConfigureAwait(false);

			(fileStream, fileName) = Utils.GetRandomImage();
			await client.Rooms.UpdateDigitalSignageMediaAsync(contentId, fileName, fileStream, cancellationToken).ConfigureAwait(false);

			//await client.Rooms.UpdateDigitalSignageItemAsync(contentId, null, null, true, DateTime.UtcNow.AddDays(1), cancellationToken).ConfigureAwait(false);
			//await log.WriteLineAsync($"Digital signage content item with ID: {contentId} has been updated").ConfigureAwait(false);

			var urlId = await client.Rooms.CreateDigitalSignageUrlAsync("ZoomNet Integration Testing: URL", "https://zoom.us", folderId, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"A new digital signage content URL was created with ID: {urlId}", cancellationToken).ConfigureAwait(false);

			await client.Rooms.UpdateDigitalSignageItemAsync(urlId, "ZoomNet Integration Testing: updated", "http://google.com", null, null, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Digital signage content URL with ID: {urlId} has been updated", cancellationToken).ConfigureAwait(false);

			var playlistId = await client.Rooms.CreateDigitalSignageContentPlaylistAsync("ZoomNet Integration Testing: Playlist", cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"A new digital signage content playlist was created with ID: {playlistId}", cancellationToken).ConfigureAwait(false);

			await client.Rooms.UpdateDigitalSignageContentPlaylistAsync(playlistId, "ZoomNet Integration Testing: Playlist - Updated", cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Digital signage content playlist with ID: {playlistId} has been updated", cancellationToken).ConfigureAwait(false);

			var items = new[] { (contentId, 10), (urlId, 20) };
			await client.Rooms.UpdateDigitalSignageContentPlaylistItemsAsync(playlistId, items, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Digital signage content playlist with ID: {playlistId} has been updated with {items.Length} items", cancellationToken).ConfigureAwait(false);

			// I have not been able to test this code because I am getting "HTTP 403 Forbidden" with the following payload: { "code":403,"message":"Access restricted."}
			//await client.Rooms.UpdateDigitalSignagePublishedRoomsAsync(playlistId, [room.Id], cancellationToken).ConfigureAwait(false);
			//await log.WriteLineAsync($"Digital signage content playlist with ID: {playlistId} has been published to room with ID: {room.Id}").ConfigureAwait(false);

			var backgroundFolderId = await client.Rooms.CreateBackgroundImageFolderAsync("ZoomNet Integration Testing: Background Folder", cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"A new background image folder was created with ID: {backgroundFolderId}", cancellationToken).ConfigureAwait(false);

			await client.Rooms.UpdateBackgroundImageFolderAsync(backgroundFolderId, "ZoomNet Integration Testing: Background Folder - Updated", cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Background image folder with ID: {backgroundFolderId} has been updated", cancellationToken).ConfigureAwait(false);

			(fileStream, fileName) = Utils.GetRandomImage();
			var backgroundId = await client.Rooms.UploadBackgroundImageAsync(fileName, fileStream, backgroundFolderId, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"File {fileName} uploaded as a background image", cancellationToken).ConfigureAwait(false);

			(fileStream, fileName) = Utils.GetRandomImage();
			await client.Rooms.UpdateBackgroundImageAsync(backgroundId, fileName, fileStream, null, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Background image with ID: {backgroundId} has been updated", cancellationToken).ConfigureAwait(false);

			var contentFolder = await client.Rooms.GetDigitalSignageContentFolderAsync(folderId, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Digital signage content folder with ID: {folderId} has been retrieved", cancellationToken).ConfigureAwait(false);

			var contentItem = await client.Rooms.GetDigitalSignageContentItemAsync(contentId, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Digital signage content item with ID: {contentId} has been retrieved", cancellationToken).ConfigureAwait(false);

			contentItem = await client.Rooms.GetDigitalSignageContentItemAsync(urlId, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Digital signage content item with ID: {urlId} has been retrieved", cancellationToken).ConfigureAwait(false);

			var playlist = await client.Rooms.GetDigitalSignageContentPlaylistAsync(playlistId, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Digital signage content playlist with ID: {playlistId} has been retrieved", cancellationToken).ConfigureAwait(false);

			var playlistItems = await client.Rooms.GetDigitalSignageContentPlaylistItemsAsync(playlistId, 30, null, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"There are {playlistItems.TotalRecords} items in playlist with ID: {playlistId}", cancellationToken).ConfigureAwait(false);

			var backgroundImage = await client.Rooms.GetBackgroundImageAsync(backgroundId, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Background image with ID: {backgroundId} has been retrieved", cancellationToken).ConfigureAwait(false);

			var backgroundImageFolder = await client.Rooms.GetBackgroundImageFolderAsync(backgroundFolderId, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Background image folder with ID: {backgroundFolderId} has been retrieved", cancellationToken).ConfigureAwait(false);

			var defaultBackgroundImages = await client.Rooms.GetDefaultBackgroundImagesAsync(30, null, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"There are {defaultBackgroundImages.TotalRecords} default background images", cancellationToken).ConfigureAwait(false);

			var contentItems = await client.Rooms.GetDigitalSignageContentItemsAsync(30, null, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"There are {contentItems.TotalRecords} digital signage content items", cancellationToken).ConfigureAwait(false);

			var playlists = await client.Rooms.GetDigitalSignageContentPlaylistsAsync(30, null, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"There are {playlists.TotalRecords} digital signage content playlists", cancellationToken).ConfigureAwait(false);

			var backgroundImages = await client.Rooms.GetBackgroundImagesAsync(backgroundFolderId, 30, null, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"There are {backgroundImages.TotalRecords} background images", cancellationToken).ConfigureAwait(false);

			var backgroundFolders = await client.Rooms.GetBackgroundImageFoldersAsync(30, null, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"There are {backgroundFolders.TotalRecords} background image folders", cancellationToken).ConfigureAwait(false);

			await client.Rooms.DeleteDigitalSignageContentItemAsync(contentId, false, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Digital signage content item with ID: {contentId} has been deleted", cancellationToken).ConfigureAwait(false);

			await client.Rooms.DeleteDigitalSignageContentItemAsync(urlId, false, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Digital signage content URL with ID: {urlId} has been deleted", cancellationToken).ConfigureAwait(false);

			await client.Rooms.DeleteDigitalSignageContentFolderAsync(folderId, false, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Digital signage content folder with ID: {folderId} has been deleted", cancellationToken).ConfigureAwait(false);

			await client.Rooms.DeleteDigitalSignageContentPlaylistAsync(playlistId, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Digital signage content playlist with ID: {playlistId} has been deleted", cancellationToken).ConfigureAwait(false);

			await client.Rooms.DeleteBackgroundImageAsync(backgroundId, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Background image with ID: {backgroundId} has been deleted", cancellationToken).ConfigureAwait(false);

			await client.Rooms.DeleteBackgroundImageFolderAsync(backgroundFolderId, cancellationToken).ConfigureAwait(false);
			await log.WriteLineAsync($"Background image folder with ID: {backgroundFolderId} has been deleted", cancellationToken).ConfigureAwait(false);

			await CleanUpAllLocations(client, log, cancellationToken).ConfigureAwait(false);
		}

		private static async Task CleanUpAllLocations(IZoomClient client, TextWriter log, CancellationToken cancellationToken)
		{
			var paginatedLocations = await client.Rooms.GetAllLocationsAsync(null, null, 100, null, cancellationToken).ConfigureAwait(false);

			var locationsToBeDeleted = paginatedLocations.Records
				.Where(l => l.Name.StartsWith("ZoomNet Integration Testing:", StringComparison.OrdinalIgnoreCase))
				.ToArray();
			await log.WriteLineAsync($"There are {locationsToBeDeleted.Length} locations to be deleted", cancellationToken).ConfigureAwait(false);

			// Order is important: floors must be deleted before buildings, buildings before campuses, campuses before cities, and so on.
			await CleanUpLocations(locationsToBeDeleted.Where(l => l.Type == RoomLocationType.Floor), client, log, cancellationToken).ConfigureAwait(false);
			await CleanUpLocations(locationsToBeDeleted.Where(l => l.Type == RoomLocationType.Building), client, log, cancellationToken).ConfigureAwait(false);
			await CleanUpLocations(locationsToBeDeleted.Where(l => l.Type == RoomLocationType.Campus), client, log, cancellationToken).ConfigureAwait(false);
			await CleanUpLocations(locationsToBeDeleted.Where(l => l.Type == RoomLocationType.City), client, log, cancellationToken).ConfigureAwait(false);
			await CleanUpLocations(locationsToBeDeleted.Where(l => l.Type == RoomLocationType.State), client, log, cancellationToken).ConfigureAwait(false);
			await CleanUpLocations(locationsToBeDeleted.Where(l => l.Type == RoomLocationType.Country), client, log, cancellationToken).ConfigureAwait(false);
		}

		private static async Task CleanUpLocations(IEnumerable<RoomLocation> locations, IZoomClient client, TextWriter log, CancellationToken cancellationToken)
		{
			var cleanUpTasks = locations
				.Select(async oldLocation =>
				{
					await client.Rooms.DeleteLocationAsync(oldLocation.Id, cancellationToken).ConfigureAwait(false);
					await log.WriteLineAsync($"Location {oldLocation.Id} deleted", cancellationToken).ConfigureAwait(false);
					await Task.Delay(250, cancellationToken).ConfigureAwait(false);    // Brief pause to ensure Zoom has time to catch up
				});
			await Task.WhenAll(cleanUpTasks).ConfigureAwait(false);
		}
	}
}
