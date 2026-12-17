using System;
using Newtonsoft.Json;

namespace BlackDeck;

[Serializable]
public class NetworkPlayerDeckCardSkin
{
	[JsonProperty("skinId")]
	private string skinId;

	[JsonProperty("level")]
	private int level;

	[JsonProperty("isSelected")]
	private bool isSelected;

	[JsonIgnore]
	public string SkinId => null;

	[JsonIgnore]
	public int Level => 0;

	[JsonIgnore]
	public bool IsSelected => false;

	[JsonConstructor]
	public NetworkPlayerDeckCardSkin()
	{
	}

	public NetworkPlayerDeckCardSkin(string skinId, int level, bool isSelected)
	{
	}
}
