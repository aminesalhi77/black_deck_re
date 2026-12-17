using System.Runtime.Serialization;

namespace Nakama;

internal class ChannelLeaveMessage
{
	[DataMember(Name = "channel_id")]
	[Preserve]
	public string ChannelId { get; set; }
}
