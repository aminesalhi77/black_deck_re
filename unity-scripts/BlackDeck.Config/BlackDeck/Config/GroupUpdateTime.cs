using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class GroupUpdateTime
{
	[SerializeField]
	private string group;

	[SerializeField]
	private SerializableDateTimeUtc updateTime;

	public string Group => null;

	public DateTime UpdateTime => default;
}
