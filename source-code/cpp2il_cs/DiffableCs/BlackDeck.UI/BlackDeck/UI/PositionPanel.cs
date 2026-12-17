namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class PositionPanel : BaseElement
{
	[SerializeField]
	private GameObject normalState; //Field offset: 0x30
	[SerializeField]
	private GameObject emptyState; //Field offset: 0x38
	[SerializeField]
	private TMP_Text positionText; //Field offset: 0x40
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0x48
	private GuildWarPosition _position; //Field offset: 0x50

	public GuildWarPosition Position
	{
		 get { } //Length: 8
	}

	public PositionPanel() { }

	public GuildWarPosition get_Position() { }

	public virtual void OnCreate() { }

	public void Setup(int deckIndex, NetworkGuildWarChampion champion = null) { }

}

