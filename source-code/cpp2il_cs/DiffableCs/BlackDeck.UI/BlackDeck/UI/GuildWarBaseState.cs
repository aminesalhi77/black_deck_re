namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public abstract class GuildWarBaseState : BaseElement
{
	protected const string LocKey = "Windows.Guilds.GuildWar.GuildWarsWindow."; //Field offset: 0x0
	private bool _isInitGameObject; //Field offset: 0x30
	private GameObject _gameObject; //Field offset: 0x38
	protected IFeatureGuildWar FeatureGuildWar; //Field offset: 0x40
	protected IFeatureGuilds FeatureGuilds; //Field offset: 0x48
	protected IFeatureTimer FeatureTimer; //Field offset: 0x50
	protected IFeatureDecks FeatureDecks; //Field offset: 0x58
	protected IFeatureGodsDecks FeatureGodsDecks; //Field offset: 0x60

	public GameObject State
	{
		 get { } //Length: 72
	}

	protected GuildWarBaseState() { }

	public GameObject get_State() { }

	public virtual void OnCreate() { }

	public void OnRewardsButtonClick() { }

	public void SetActiveState(bool isActiveState, WarTab warTab) { }

	protected override void Setup(WarTab warTab) { }

}

