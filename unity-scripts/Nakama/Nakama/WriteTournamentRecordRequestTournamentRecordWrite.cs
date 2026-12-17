using System.Runtime.Serialization;

namespace Nakama;

internal class WriteTournamentRecordRequestTournamentRecordWrite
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

	[Preserve]
	[DataMember(Name = "subscore")]
	public string Subscore { get; set; }
}
