namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarChampionUserPanel : PoolElement
{
	[SerializeField]
	private UserIcon userIcon; //Field offset: 0x50
	[SerializeField]
	private TMP_Text userName; //Field offset: 0x58
	[SerializeField]
	private EffectGradientText userNameEffect; //Field offset: 0x60
	[SerializeField]
	private DefaultButton userButton; //Field offset: 0x68
	[SerializeField]
	[Space]
	private GameObject checkBoxState; //Field offset: 0x70
	[SerializeField]
	private GameObject checkBoxIcon; //Field offset: 0x78
	[SerializeField]
	private GameObject checkBoxActiveState; //Field offset: 0x80
	[SerializeField]
	private GameObject checkBoxDisableState; //Field offset: 0x88
	[SerializeField]
	[Space]
	private GuildWarAmountPanel attackAmountPanel; //Field offset: 0x90
	[SerializeField]
	private GuildWarAmountPanel decksAmountPanel; //Field offset: 0x98
	[SerializeField]
	private List<GuildWarDeckPositionPoint> deckPoints; //Field offset: 0xA0
	[SerializeField]
	private GuildWarAmountPanel powersAmountPanel; //Field offset: 0xA8
	[SerializeField]
	[Space]
	private GameObject userHighlightState; //Field offset: 0xB0
	[SerializeField]
	private GameObject selectableHighlightState; //Field offset: 0xB8
	private IFeatureGuilds _featureGuilds; //Field offset: 0xC0
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0xC8
	private GuildWarChampionsPopUpDynamicController _controller; //Field offset: 0xD0
	private bool _isCheckBoxSelected; //Field offset: 0xD8
	private bool _isCheckBoxActiveState; //Field offset: 0xD9

	private bool IsCheckBoxActive
	{
		private get { } //Length: 8
		private set { } //Length: 84
	}

	private bool IsCheckBoxSelected
	{
		private get { } //Length: 8
		private set { } //Length: 40
	}

	public GuildWarChampionUserPanel() { }

	[CompilerGenerated]
	private void <OnCheckBoxClick>b__28_0() { }

	private bool get_IsCheckBoxActive() { }

	private bool get_IsCheckBoxSelected() { }

	public void OnCheckBoxClick() { }

	public virtual void OnCreate() { }

	public void OnUserClick() { }

	public virtual void ResetElement() { }

	private void set_IsCheckBoxActive(bool value) { }

	private void set_IsCheckBoxSelected(bool value) { }

	public void Setup(GuildWarChampionsPopUpDynamicController controller) { }

}

