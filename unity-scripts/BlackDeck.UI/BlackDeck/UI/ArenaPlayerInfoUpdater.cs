using System;

namespace BlackDeck.UI;

public class ArenaPlayerInfoUpdater
{
	private IFeatureGuilds _featureGuilds;

	private Action _onUpdate;

	private bool _isUpdated;

	public IDataModelArenaPlayer ArenaPlayer { get; private set; }

	public void Create()
	{
	}

	public void Setup(IDataModelArenaPlayer arenaPlayer, Action onUpdate, bool isUpdated = true)
	{
	}

	private void UpdateArenaPlayer(IDataModelArenaPlayer arenaPlayer)
	{
	}

	public void Reset()
	{
	}
}
