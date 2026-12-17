using System.Runtime.Serialization;

namespace Nakama;

internal class ApiSession : IApiSession
{
	[Preserve]
	[DataMember(Name = "created")]
	public bool Created { get; set; }

	[Preserve]
	[DataMember(Name = "refresh_token")]
	public string RefreshToken { get; set; }

	[Preserve]
	[DataMember(Name = "token")]
	public string Token { get; set; }
}
