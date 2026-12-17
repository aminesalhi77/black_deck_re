using System.Runtime.Serialization;

namespace Nakama;

internal class ApiUpdateGroupRequest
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

	[DataMember(Name = "name")]
	[Preserve]
	public string Name { get; set; }

	[Preserve]
	[DataMember(Name = "open")]
	public bool Open { get; set; }
}
