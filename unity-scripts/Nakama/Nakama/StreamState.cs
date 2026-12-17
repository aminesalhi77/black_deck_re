using System.Runtime.Serialization;

namespace Nakama;

internal class StreamState : IStreamState
{
	[DataMember(Name = "sender")]
	[Preserve]
	public UserPresence SenderField { get; set; }

	[DataMember(Name = "data")]
	[Preserve]
	public string StateField { get; set; }

	[Preserve]
	[DataMember(Name = "stream")]
	public Stream StreamField { get; set; }
}
