using System.Runtime.Serialization;

namespace Nakama;

internal class ApiFriend
{
	[DataMember(Name = "state")]
	[Preserve]
	public int State { get; set; }

	[DataMember(Name = "update_time")]
	[Preserve]
	public string UpdateTime { get; set; }

	[Preserve]
	[DataMember(Name = "user")]
	public ApiUser _user { get; set; }
}
