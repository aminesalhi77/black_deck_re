using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck;

public interface IDataRequestResult
{
	[JsonIgnore]
	IReadOnlyList<IDataEventBase> Events { get; }
}
