using System.Runtime.Serialization;

namespace Nakama;

internal class ApiGroup : IApiGroup
{
	[DataMember(Name = "avatar_url")]
	[Preserve]
	public string AvatarUrl { get; set; }

	[DataMember(Name = "create_time")]
	[Preserve]
	public string CreateTime { get; set; }

	[Preserve]
	[DataMember(Name = "creator_id")]
	public string CreatorId { get; set; }

	[DataMember(Name = "description")]
	[Preserve]
	public string Description { get; set; }

	[Preserve]
	[DataMember(Name = "edge_count")]
	public int EdgeCount { get; set; }

	[Preserve]
	[DataMember(Name = "id")]
	public string Id { get; set; }

	[Preserve]
	[DataMember(Name = "lang_tag")]
	public string LangTag { get; set; }

	[Preserve]
	[DataMember(Name = "max_count")]
	public int MaxCount { get; set; }

	[DataMember(Name = "metadata")]
	[Preserve]
	public string Metadata { get; set; }

	[Preserve]
	[DataMember(Name = "name")]
	public string Name { get; set; }

	[DataMember(Name = "open")]
	[Preserve]
	public bool Open { get; set; }

	[DataMember(Name = "update_time")]
	[Preserve]
	public string UpdateTime { get; set; }
}
