using System;
using UnityEngine;

namespace BlackDeck;

[Serializable]
public class SerializableDateTimeUtc : ISerializationCallbackReceiver
{
	private const string Format = "yyyy-MM-ddTHH:mm:ss";

	public DateTime Value;

	[SerializeField]
	private string text;

	public SerializableDateTimeUtc()
	{
	}

	public SerializableDateTimeUtc(DateTime value)
	{
	}

	public SerializableDateTimeUtc(string value)
	{
	}

	public static implicit operator SerializableDateTimeUtc(DateTime value)
	{
		return null;
	}

	public void OnAfterDeserialize()
	{
	}

	public void OnBeforeSerialize()
	{
	}

	public override string ToString()
	{
		return null;
	}

	private void Set(DateTime value)
	{
	}
}
