using System.Runtime.Serialization;

namespace Nakama;

internal class ApiChannelMessage : IApiChannelMessage
{
	[Preserve]
	[DataMember(Name = "channel_id")]
	public string ChannelId { get; set; }

	[DataMember(Name = "code")]
	[Preserve]
	public int Code { get; set; }

	[DataMember(Name = "content")]
	[Preserve]
	public string Content { get; set; }

	[Preserve]
	[DataMember(Name = "create_time")]
	public string CreateTime { get; set; }

	[DataMember(Name = "group_id")]
	[Preserve]
	public string GroupId { get; set; }

	[DataMember(Name = "message_id")]
	[Preserve]
	public string MessageId { get; set; }

	[DataMember(Name = "persistent")]
	[Preserve]
	public bool Persistent { get; set; }

	[Preserve]
	[DataMember(Name = "room_name")]
	public string RoomName { get; set; }

	[Preserve]
	[DataMember(Name = "sender_id")]
	public string SenderId { get; set; }

	[Preserve]
	[DataMember(Name = "update_time")]
	public string UpdateTime { get; set; }

	[Preserve]
	[DataMember(Name = "user_id_one")]
	public string UserIdOne { get; set; }

	[Preserve]
	[DataMember(Name = "user_id_two")]
	public string UserIdTwo { get; set; }

	[Preserve]
	[DataMember(Name = "username")]
	public string Username { get; set; }
}
