using System.Runtime.Serialization;

namespace Nakama;

internal class ChannelRemoveMessage
{
	[DataMember(Name = "channel_id")]
	[Preserve]
	public string ChannelId { get; set; }

	[Preserve]
	[DataMember(Name = "message_id")]
	public string MessageId { get; set; }
}
