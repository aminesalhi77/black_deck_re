using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Nakama;

internal class ApiChannelMessageList : IApiChannelMessageList
{
	[Preserve]
	[DataMember(Name = "cacheable_cursor")]
	public string CacheableCursor { get; set; }

	[IgnoreDataMember]
	public IEnumerable<IApiChannelMessage> Messages => null;

	[Preserve]
	[DataMember(Name = "messages")]
	public List<ApiChannelMessage> _messages { get; set; }

	[DataMember(Name = "next_cursor")]
	[Preserve]
	public string NextCursor { get; set; }

	[DataMember(Name = "prev_cursor")]
	[Preserve]
	public string PrevCursor { get; set; }
}
