using System;

namespace BlackDeck.Feature;

[Serializable]
public class GuildContext
{
	public string GuildId { get; set; }

	public GuildRole Role { get; set; }

	public int GuildLevel { get; set; }

	public string Shard { get; set; }
}
