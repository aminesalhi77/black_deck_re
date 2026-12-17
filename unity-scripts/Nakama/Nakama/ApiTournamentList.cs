using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class ApiTournamentList
{
	[DataMember(Name = "cursor")]
	[Preserve]
	public string Cursor { get; set; }

	[DataMember(Name = "tournaments")]
	[Preserve]
	public List<ApiTournament> _tournaments { get; set; }
}
