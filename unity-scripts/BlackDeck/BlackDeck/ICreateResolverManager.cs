using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck;

public interface ICreateResolverManager
{
	IReadOnlyList<JsonConverter> GetConverters { get; }
}
