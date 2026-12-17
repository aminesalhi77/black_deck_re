using System.Collections.Generic;

namespace Nakama;

public interface IApiStorageObjectAcks
{
	IEnumerable<IApiStorageObjectAck> Acks { get; }
}
