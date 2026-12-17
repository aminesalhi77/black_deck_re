using System.Runtime.Serialization;

namespace Nakama;

internal class ChannelUpdateMessage
{
	[DataMember(Name = "channel_id")]
	[Preserve]
	public string ChannelId { get; set; }

	[DataMember(Name = "message_id")]
	[Preserve]
	public string MessageId { get; set; }

	[DataMember(Name = "content")]
	[Preserve]
	public string Content { get; set; }
}
