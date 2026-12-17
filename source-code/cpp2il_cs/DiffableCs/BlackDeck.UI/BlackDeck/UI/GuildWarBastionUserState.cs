namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarBastionUserState : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDeckCard, Boolean> <>9__14_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <SetupInitialDeckStats>b__14_0(IDeckCard c) { }

	}

	[SerializeField]
	private UserIcon userIcon; //Field offset: 0x30
	[SerializeField]
	[Space]
	private TMP_Text userName; //Field offset: 0x38
	[SerializeField]
	private EffectGradientText userNameEffect; //Field offset: 0x40
	[SerializeField]
	[Space]
	private TMP_Text userDpText; //Field offset: 0x48
	[SerializeField]
	[Space]
	private GameObject altarHealthPanel; //Field offset: 0x50
	[SerializeField]
	private TMP_Text altarHealthText; //Field offset: 0x58
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x60
	private IFeatureGuildWar _featureGuildWar; //Field offset: 0x68
	private IFeatureCardsStats _featureCardsStats; //Field offset: 0x70

	public GuildWarBastionUserState() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	public void Setup(NetworkUserInfo userInfo, bool isGodSlot, bool isDefenderAlive, bool isInFight) { }

	public void Setup(NetworkUserInfo userInfo, bool isGodSlot) { }

	private void SetupInitialDeckStats(NetworkUserInfo userInfo, bool isGodSlot) { }

	private void SetupUserPanel(NetworkUserInfo userInfo) { }

}

