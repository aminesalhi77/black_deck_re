namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildProgressPanel : BaseElement
{
	[SerializeField]
	private TMP_Text levelText; //Field offset: 0x30
	[SerializeField]
	[Space]
	private TMP_Text progressBarText; //Field offset: 0x38
	[SerializeField]
	private Slider progressBarSlider; //Field offset: 0x40
	[SerializeField]
	private GameObject progressBarState; //Field offset: 0x48
	[SerializeField]
	private DefaultButton button; //Field offset: 0x50
	private IFeatureGuilds _featureGuilds; //Field offset: 0x58

	public GuildProgressPanel() { }

	public void OpenGuildProgressOnClick() { }

	public void Setup(NetworkGuildInfo guildInfo) { }

}

