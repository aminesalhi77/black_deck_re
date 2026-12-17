using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class Channel : IChannel
{
	[Preserve]
	[DataMember(Name = "id")]
	public string Id { get; set; }

	public IEnumerable<IUserPresence> Presences => null;

	[DataMember(Name = "presences")]
	[Preserve]
	public List<UserPresence> _presences { get; set; }

	[DataMember(Name = "self")]
	[Preserve]
	public UserPresence _self { get; set; }

	[Preserve]
	[DataMember(Name = "room_name")]
	public string RoomName { get; set; }

	[Preserve]
	[DataMember(Name = "group_id")]
	public string GroupId { get; set; }

	[DataMember(Name = "user_id_one")]
	[Preserve]
	public string UserIdOne { get; set; }

	[DataMember(Name = "user_id_two")]
	[Preserve]
	public string UserIdTwo { get; set; }
}
