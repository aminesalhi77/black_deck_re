using System.Collections.Generic;

namespace Sentry;

public interface IHasData
{
	IReadOnlyDictionary<string, object?> Data { get; }
}
