using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class ApiAccountFacebookInstantGame
{
	[Preserve]
	[DataMember(Name = "signed_player_info")]
	public string SignedPlayerInfo { get; set; }

	[Preserve]
	[DataMember(Name = "vars")]
	public Dictionary<string, string> _vars { get; set; }
}
