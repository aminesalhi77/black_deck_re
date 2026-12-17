using System;
using UnityEngine;

namespace BlackDeck.Config;

[Serializable]
public class AIDungeonConfig
{
	[SerializeField]
	private string id;

	[SerializeField]
	private DataAI bot;

	[SerializeField]
	private DataAI player;

	public string Id => null;

	public IDataAI Bot => null;

	public IDataAI Player => null;
}
