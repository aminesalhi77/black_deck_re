using Newtonsoft.Json;

namespace BlackDeck;

public interface INetworkResult
{
	[JsonIgnore]
	bool IsOk { get; }
}
