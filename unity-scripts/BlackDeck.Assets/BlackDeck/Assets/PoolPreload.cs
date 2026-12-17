using System;
using UnityEngine;

namespace BlackDeck.Assets;

[Serializable]
public sealed class PoolPreload
{
	[SerializeField]
	public string poolTag;

	[SerializeField]
	public MonoBehaviour monoBehaviour;
}
