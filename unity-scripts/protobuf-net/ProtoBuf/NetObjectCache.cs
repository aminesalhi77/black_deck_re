using System.Collections.Generic;
using ProtoBuf.Meta;

namespace ProtoBuf;

internal sealed class NetObjectCache
{
	private MutableList underlyingList;

	private object rootObject;

	private int trapStartIndex;

	private Dictionary<string, int> stringKeys;

	private Dictionary<object, int> objectKeys;

	private MutableList List => null;

	internal void SetKeyedObject(int key, object value)
	{
	}

	internal void RegisterTrappedObject(object value)
	{
	}

	internal void Clear()
	{
	}
}
