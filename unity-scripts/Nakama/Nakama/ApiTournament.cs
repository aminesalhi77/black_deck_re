using System.Runtime.Serialization;

namespace Nakama;

internal class ApiTournament
{
	[DataMember(Name = "authoritative")]
	[Preserve]
	public bool Authoritative { get; set; }

	[Preserve]
	[DataMember(Name = "can_enter")]
	public bool CanEnter { get; set; }

	[Preserve]
	[DataMember(Name = "category")]
	public int Category { get; set; }

	[Preserve]
	[DataMember(Name = "create_time")]
	public string CreateTime { get; set; }

	[Preserve]
	[DataMember(Name = "description")]
	public string Description { get; set; }

	[DataMember(Name = "duration")]
	[Preserve]
	public int Duration { get; set; }

	[DataMember(Name = "end_active")]
	[Preserve]
	public int EndActive { get; set; }

	[DataMember(Name = "end_time")]
	[Preserve]
	public string EndTime { get; set; }

	[Preserve]
	[DataMember(Name = "id")]
	public string Id { get; set; }

	[Preserve]
	[DataMember(Name = "max_num_score")]
	public int MaxNumScore { get; set; }

	[DataMember(Name = "max_size")]
	[Preserve]
	public int MaxSize { get; set; }

	[Preserve]
	[DataMember(Name = "metadata")]
	public string Metadata { get; set; }

	[Preserve]
	[DataMember(Name = "next_reset")]
	public int NextReset { get; set; }

	[DataMember(Name = "operator")]
	[Preserve]
	public ApiOperator _operator { get; set; }

	[Preserve]
	[DataMember(Name = "prev_reset")]
	public int PrevReset { get; set; }

	[DataMember(Name = "size")]
	[Preserve]
	public int Size { get; set; }

	[Preserve]
	[DataMember(Name = "sort_order")]
	public int SortOrder { get; set; }

	[Preserve]
	[DataMember(Name = "start_active")]
	public int StartActive { get; set; }

	[Preserve]
	[DataMember(Name = "start_time")]
	public string StartTime { get; set; }

	[Preserve]
	[DataMember(Name = "title")]
	public string Title { get; set; }
}
