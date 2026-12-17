using System.Collections.Generic;

namespace Nakama;

public interface IApiStorageObjects
{
	IEnumerable<IApiStorageObject> Objects { get; }
}
