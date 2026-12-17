using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck;

[Serializable]
public class SerializableDictionary<TKey, TValue> : Dictionary<TKey, TValue>, ISerializationCallbackReceiver where TKey : notnull where TValue : notnull
{
	[SerializeField]
	private List<TKey> keyData;

	[SerializeField]
	private List<TValue> valueData;

	void ISerializationCallbackReceiver.OnAfterDeserialize()
	{
	}

	void ISerializationCallbackReceiver.OnBeforeSerialize()
	{
	}
}
