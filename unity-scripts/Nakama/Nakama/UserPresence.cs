using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class UserPresence : IUserPresence
{
	internal static readonly IReadOnlyList<UserPresence> NoPresences;

	[DataMember(Name = "persistence")]
	[Preserve]
	public bool Persistence { get; set; }

	[DataMember(Name = "session_id")]
	[Preserve]
	public string SessionId { get; set; }

	[DataMember(Name = "status")]
	[Preserve]
	public string Status { get; set; }

	[DataMember(Name = "username")]
	[Preserve]
	public string Username { get; set; }

	[Preserve]
	[DataMember(Name = "user_id")]
	public string UserId { get; set; }
}
