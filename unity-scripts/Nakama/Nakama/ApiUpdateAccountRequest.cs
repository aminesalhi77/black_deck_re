using System.Runtime.Serialization;

namespace Nakama;

internal class ApiUpdateAccountRequest
{
	[DataMember(Name = "avatar_url")]
	[Preserve]
	public string AvatarUrl { get; set; }

	[DataMember(Name = "display_name")]
	[Preserve]
	public string DisplayName { get; set; }

	[DataMember(Name = "lang_tag")]
	[Preserve]
	public string LangTag { get; set; }

	[DataMember(Name = "location")]
	[Preserve]
	public string Location { get; set; }

	[DataMember(Name = "timezone")]
	[Preserve]
	public string Timezone { get; set; }

	[Preserve]
	[DataMember(Name = "username")]
	public string Username { get; set; }

	public override string ToString()
	{
		return null;
	}
}
