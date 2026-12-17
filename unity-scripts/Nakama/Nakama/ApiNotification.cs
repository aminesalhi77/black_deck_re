using System.Runtime.Serialization;

namespace Nakama;

internal class ApiNotification : IApiNotification
{
	[Preserve]
	[DataMember(Name = "code")]
	public int Code { get; set; }

	[Preserve]
	[DataMember(Name = "content")]
	public string Content { get; set; }

	[Preserve]
	[DataMember(Name = "create_time")]
	public string CreateTime { get; set; }

	[DataMember(Name = "id")]
	[Preserve]
	public string Id { get; set; }

	[DataMember(Name = "persistent")]
	[Preserve]
	public bool Persistent { get; set; }

	[DataMember(Name = "sender_id")]
	[Preserve]
	public string SenderId { get; set; }

	[DataMember(Name = "subject")]
	[Preserve]
	public string Subject { get; set; }
}
