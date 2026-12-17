using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class ChannelPresenceEvent : IChannelPresenceEvent
{
	[DataMember(Name = "channel_id")]
	[Preserve]
	public string ChannelId { get; set; }

	public IEnumerable<IUserPresence> Joins => null;

	[DataMember(Name = "joins")]
	[Preserve]
	public List<UserPresence> _joins { get; set; }

	public IEnumerable<IUserPresence> Leaves => null;

	[Preserve]
	[DataMember(Name = "leaves")]
	public List<UserPresence> _leaves { get; set; }

	[DataMember(Name = "room_name")]
	[Preserve]
	public string RoomName { get; set; }

	[DataMember(Name = "group_id")]
	[Preserve]
	public string GroupId { get; set; }

	[Preserve]
	[DataMember(Name = "user_id_one")]
	public string UserIdOne { get; set; }

	[Preserve]
	[DataMember(Name = "user_id_two")]
	public string UserIdTwo { get; set; }
}
