using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class ApiTournamentRecordList
{
	[DataMember(Name = "next_cursor")]
	[Preserve]
	public string NextCursor { get; set; }

	[Preserve]
	[DataMember(Name = "owner_records")]
	public List<ApiLeaderboardRecord> _ownerRecords { get; set; }

	[Preserve]
	[DataMember(Name = "prev_cursor")]
	public string PrevCursor { get; set; }

	[Preserve]
	[DataMember(Name = "rank_count")]
	public string RankCount { get; set; }

	[Preserve]
	[DataMember(Name = "records")]
	public List<ApiLeaderboardRecord> _records { get; set; }
}
