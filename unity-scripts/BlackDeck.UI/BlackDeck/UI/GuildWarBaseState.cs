using UnityEngine;

namespace BlackDeck.UI;

public abstract class GuildWarBaseState : BaseElement
{
	private bool _isInitGameObject;

	private GameObject _gameObject;

	protected IFeatureGuildWar FeatureGuildWar;

	protected IFeatureGuilds FeatureGuilds;

	protected IFeatureTimer FeatureTimer;

	protected IFeatureDecks FeatureDecks;

	protected IFeatureGodsDecks FeatureGodsDecks;

	protected const string LocKey = "Windows.Guilds.GuildWar.GuildWarsWindow.";

	public GameObject State => null;

	public override void OnCreate()
	{
	}

	public void SetActiveState(bool isActiveState, WarTab warTab)
	{
	}

	public void OnRewardsButtonClick()
	{
	}

	protected virtual void Setup(WarTab warTab)
	{
	}
}
