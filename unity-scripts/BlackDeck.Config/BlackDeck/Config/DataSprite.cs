using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
internal class DataSprite : IDataSprite
{
	[SerializeField]
	private string id;

	[SerializeField]
	private int index;

	public string ID => null;

	public int Index => 0;

	public DataSprite(string id, int index)
	{
	}
}
