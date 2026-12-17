using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class AvatarConfig : IAvatarConfig
{
	[SerializeField]
	private int id;

	[SerializeField]
	private SerializableDateTimeUtc unlockTime;

	public int Id => 0;

	public DateTime UnlockTime => default;

	public bool IsAvailable(DateTime current)
	{
		return false;
	}
}
