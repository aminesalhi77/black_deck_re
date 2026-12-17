using System.Runtime.Serialization;

namespace Nakama;

internal class ApiListSubscriptionsRequest
{
	[Preserve]
	[DataMember(Name = "cursor")]
	public string Cursor { get; set; }

	[DataMember(Name = "limit")]
	[Preserve]
	public int Limit { get; set; }

	public override string ToString()
	{
		return null;
	}
}
