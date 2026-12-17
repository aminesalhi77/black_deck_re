using System.Collections.Generic;

namespace Nakama;

public interface IApiAccountDevice
{
	string Id { get; }

	IDictionary<string, string> Vars { get; }
}
