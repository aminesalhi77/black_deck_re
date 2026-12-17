using System.Runtime.Serialization;

namespace Nakama;

internal class WriteLeaderboardRecordRequestLeaderboardRecordWrite
{
	[DataMember(Name = "metadata")]
	[Preserve]
	public string Metadata { get; set; }

	[Preserve]
	[DataMember(Name = "operator")]
	public ApiOperator _operator { get; set; }

	[Preserve]
	[DataMember(Name = "score")]
	public string Score { get; set; }

	[DataMember(Name = "subscore")]
	[Preserve]
	public string Subscore { get; set; }
}
