using System;
using UnityEngine;

namespace BlackDeck;

[Serializable]
public class AutoCreateResource
{
	[SerializeField]
	public ConfigEnums.ResourceType type;

	[SerializeField]
	public int count;
}
