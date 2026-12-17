using System.Collections.Generic;

namespace Nakama;

public interface IApiAccount
{
	string CustomId { get; }

	IEnumerable<IApiAccountDevice> Devices { get; }

	string DisableTime { get; }

	IApiUser User { get; }

	string VerifyTime { get; }
}
