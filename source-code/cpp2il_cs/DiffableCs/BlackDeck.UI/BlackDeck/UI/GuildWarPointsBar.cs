namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarPointsBar : BaseElement
{
	private const string PointsLeftFormat = "<sprite name=Skull_gw> {0}"; //Field offset: 0x0
	private const string PointsRightFormat = "{0} <sprite name=Skull_gw>"; //Field offset: 0x0
	[SerializeField]
	private GuildIconName leftGuildIcon; //Field offset: 0x30
	[SerializeField]
	private GuildIconName rightGuildIcon; //Field offset: 0x38
	[SerializeField]
	[Space]
	private TMP_Text leftPointsText; //Field offset: 0x40
	[SerializeField]
	private TMP_Text rightPointsText; //Field offset: 0x48
	[SerializeField]
	private GuildWarProgressPanel progressPanel; //Field offset: 0x50
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0x58
	private IFeatureGuilds _featureGuilds; //Field offset: 0x60
	private string _warId; //Field offset: 0x68

	public RectTransform RightGuildIconRect
	{
		 get { } //Length: 28
	}

	public GuildWarPointsBar() { }

	public RectTransform get_RightGuildIconRect() { }

	public virtual void OnCreate() { }

	public void RefreshBar() { }

	public void RefreshBar(string warId) { }

	public virtual void ResetElement() { }

	public void Setup(NetworkGuildWarInfo guildWarInfo) { }

	[NullableContext(0)]
	private void SetupBar(ValueTuple<Int32, Int32> points) { }

}

