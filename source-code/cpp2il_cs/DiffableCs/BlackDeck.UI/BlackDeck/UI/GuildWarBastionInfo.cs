namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarBastionInfo : BaseElement
{
	[SerializeField]
	private BastionPositionIcon bastionPositionIcon; //Field offset: 0x30
	[SerializeField]
	private TMP_Text titleText; //Field offset: 0x38
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0x40

	public bool IsActive
	{
		 set { } //Length: 40
	}

	public GuildWarBastionInfo() { }

	public virtual void OnCreate() { }

	public void set_IsActive(bool value) { }

	public void Setup(GuildWarPosition position) { }

}

