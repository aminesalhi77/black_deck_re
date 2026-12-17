using System.Runtime.Serialization;

namespace Nakama;

internal class ApiLeaderboardRecord : IApiLeaderboardRecord
{
	[DataMember(Name = "create_time")]
	[Preserve]
	public string CreateTime { get; set; }

	[DataMember(Name = "expiry_time")]
	[Preserve]
	public string ExpiryTime { get; set; }

	[Preserve]
	[DataMember(Name = "leaderboard_id")]
	public string LeaderboardId { get; set; }

	[DataMember(Name = "max_num_score")]
	[Preserve]
	public int MaxNumScore { get; set; }

	[Preserve]
	[DataMember(Name = "metadata")]
	public string Metadata { get; set; }

	[DataMember(Name = "num_score")]
	[Preserve]
	public int NumScore { get; set; }

	[Preserve]
	[DataMember(Name = "owner_id")]
	public string OwnerId { get; set; }

	[Preserve]
	[DataMember(Name = "rank")]
	public string Rank { get; set; }

	[DataMember(Name = "score")]
	[Preserve]
	public string Score { get; set; }

	[DataMember(Name = "subscore")]
	[Preserve]
	public string Subscore { get; set; }

	[DataMember(Name = "update_time")]
	[Preserve]
	public string UpdateTime { get; set; }

	[Preserve]
	[DataMember(Name = "username")]
	public string Username { get; set; }
}
