using System.Runtime.Serialization;

namespace Nakama;

internal class ApiUser : IApiUser
{
	[Preserve]
	[DataMember(Name = "apple_id")]
	public string AppleId { get; set; }

	[DataMember(Name = "avatar_url")]
	[Preserve]
	public string AvatarUrl { get; set; }

	[Preserve]
	[DataMember(Name = "create_time")]
	public string CreateTime { get; set; }

	[DataMember(Name = "display_name")]
	[Preserve]
	public string DisplayName { get; set; }

	[DataMember(Name = "edge_count")]
	[Preserve]
	public int EdgeCount { get; set; }

	[Preserve]
	[DataMember(Name = "facebook_id")]
	public string FacebookId { get; set; }

	[Preserve]
	[DataMember(Name = "facebook_instant_game_id")]
	public string FacebookInstantGameId { get; set; }

	[DataMember(Name = "gamecenter_id")]
	[Preserve]
	public string GamecenterId { get; set; }

	[Preserve]
	[DataMember(Name = "google_id")]
	public string GoogleId { get; set; }

	[DataMember(Name = "id")]
	[Preserve]
	public string Id { get; set; }

	[DataMember(Name = "lang_tag")]
	[Preserve]
	public string LangTag { get; set; }

	[DataMember(Name = "location")]
	[Preserve]
	public string Location { get; set; }

	[Preserve]
	[DataMember(Name = "metadata")]
	public string Metadata { get; set; }

	[DataMember(Name = "online")]
	[Preserve]
	public bool Online { get; set; }

	[Preserve]
	[DataMember(Name = "steam_id")]
	public string SteamId { get; set; }

	[DataMember(Name = "timezone")]
	[Preserve]
	public string Timezone { get; set; }

	[DataMember(Name = "update_time")]
	[Preserve]
	public string UpdateTime { get; set; }

	[Preserve]
	[DataMember(Name = "username")]
	public string Username { get; set; }
}
