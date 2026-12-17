using System.Runtime.Serialization;

namespace Nakama;

internal class ChannelMessageAck : IChannelMessageAck
{
	[Preserve]
	[DataMember(Name = "channel_id")]
	public string ChannelId { get; set; }

	[DataMember(Name = "code")]
	[Preserve]
	public int Code { get; set; }

	[DataMember(Name = "create_time")]
	[Preserve]
	public string CreateTime { get; set; }

	[Preserve]
	[DataMember(Name = "message_id")]
	public string MessageId { get; set; }

	[Preserve]
	[DataMember(Name = "persistent")]
	public bool Persistent { get; set; }

	[Preserve]
	[DataMember(Name = "update_time")]
	public string UpdateTime { get; set; }

	[Preserve]
	[DataMember(Name = "username")]
	public string Username { get; set; }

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
