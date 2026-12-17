using System.Runtime.Serialization;

namespace Nakama;

internal class ApiCreateGroupRequest
{
	[DataMember(Name = "avatar_url")]
	[Preserve]
	public string AvatarUrl { get; set; }

	[DataMember(Name = "description")]
	[Preserve]
	public string Description { get; set; }

	[DataMember(Name = "lang_tag")]
	[Preserve]
	public string LangTag { get; set; }

	[DataMember(Name = "max_count")]
	[Preserve]
	public int MaxCount { get; set; }

	[Preserve]
	[DataMember(Name = "name")]
	public string Name { get; set; }

	[DataMember(Name = "open")]
	[Preserve]
	public bool Open { get; set; }
}
