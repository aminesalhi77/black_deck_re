using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class ApiLeaderboardRecordList
{
	[Preserve]
	[DataMember(Name = "next_cursor")]
	public string NextCursor { get; set; }

	[Preserve]
	[DataMember(Name = "owner_records")]
	public List<ApiLeaderboardRecord> _ownerRecords { get; set; }

	[DataMember(Name = "prev_cursor")]
	[Preserve]
	public string PrevCursor { get; set; }

	[Preserve]
	[DataMember(Name = "rank_count")]
	public string RankCount { get; set; }

	[DataMember(Name = "records")]
	[Preserve]
	public List<ApiLeaderboardRecord> _records { get; set; }
}
