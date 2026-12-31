using System.Threading;
using System.Threading.Tasks;
using ZoomNet.Models;

namespace ZoomNet.Resources
{
	/// <summary>
	/// Allows you to manage contacts.
	/// </summary>
	/// <remarks>
	/// See <a href="https://marketplace.zoom.us/docs/api-reference/zoom-api/contacts/">Zoom documentation</a> for more information.
	/// </remarks>
	public interface IContacts
	{
		/// <summary>
		/// Retrieve the current user's contacts.
		/// </summary>
		/// <param name="type">The type of contacts.</param>
		/// <param name="recordsPerPage">The number of records returned within a single API call.</param>
		/// <param name="pagingToken">The paging token.</param>
		/// <param name="cancellationToken">The cancellation token.</param>
		/// <returns>
		/// An array of <see cref="ContactInfo">contacts</see>.
		/// </returns>
		/// <remarks>
		/// There's a note in the Zoom API documentation that say: "This API only supports user-managed OAuth app."
		/// When invoking this method and using any other type of app, such as a Server-to-server oauth app for example,
		/// the Zoom api returns the following message: Invalid access token, does not contain scopes:[team_chat:read:list_contacts].
		/// </remarks>
		Task<PaginatedResponseWithToken<ContactBasicInfo>> GetAllAsync(ContactType type = ContactType.Internal, int recordsPerPage = 30, string pagingToken = null, CancellationToken cancellationToken = default);

		/// <summary>
		/// Search contacts.
		/// </summary>
		/// <param name="keyword">The search keyword: either first name, last name or email of the contact.</param>
		/// <param name="queryPresenceStatus">Indicate whether you want the status of a contact to be included in the response.</param>
		/// <param name="recordsPerPage">The number of records returned within a single API call.</param>
		/// <param name="pagingToken">The paging token.</param>
		/// <param name="cancellationToken">The cancellation token.</param>
		/// <returns>
		/// An array of <see cref="ContactInfo">contacts</see>.
		/// </returns>
		Task<PaginatedResponseWithToken<Contact>> SearchAsync(string keyword, bool queryPresenceStatus = true, int recordsPerPage = 1, string pagingToken = null, CancellationToken cancellationToken = default);

		/// <summary>
		/// Retrieve information about a specific contact of the current Zoom user.
		/// </summary>
		/// <param name="contactId">The unique identifier or email address of the contact.</param>
		/// <param name="queryPresenceStatus">Indicate whether you want the status of a contact to be included in the response.</param>
		/// <param name="cancellationToken">The cancellation token.</param>
		/// <returns>
		/// The <see cref="ContactInfo"/>.
		/// </returns>
		/// <remarks>
		/// There's a note in the Zoom API documentation that say: "This API only supports user-managed OAuth app."
		/// When invoking this method and using any other type of app, such as a Server-to-server oauth app for example,
		/// the Zoom api returns the following message: Invalid access token, does not contain scopes:[team_chat:read:contact].
		/// </remarks>
		Task<ContactInfo> GetAsync(string contactId, bool queryPresenceStatus = true, CancellationToken cancellationToken = default);
	}
}
