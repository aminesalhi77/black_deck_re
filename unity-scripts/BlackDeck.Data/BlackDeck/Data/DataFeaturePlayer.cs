using System.Collections.Generic;

namespace BlackDeck.Data;

public class DataFeaturePlayer : DataFeatureBase
{
	private int _lastRank;

	private NetworkPlayerSettings _settings;

	public int LastRank
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public bool IsArenaBan => false;

	public bool IsGuildsBan => false;

	public bool IsLiveopsBan => false;

	public List<string> UniqueIds { get; set; }

	public void SetSettings(NetworkPlayerSettings data, out DataEventPlayerBanStatusChanged? banStatusChangedEvent)
	{
		banStatusChangedEvent = null;
	}

	public string GetUniqueId(bool temp)
	{
		return null;
	}
}
