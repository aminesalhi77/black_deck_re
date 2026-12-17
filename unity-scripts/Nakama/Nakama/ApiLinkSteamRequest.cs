using System.Runtime.Serialization;

namespace Nakama;

internal class ApiLinkSteamRequest
{
	[Preserve]
	[DataMember(Name = "account")]
	public ApiAccountSteam _account { get; set; }

	[DataMember(Name = "sync")]
	[Preserve]
	public bool Sync { get; set; }
}
