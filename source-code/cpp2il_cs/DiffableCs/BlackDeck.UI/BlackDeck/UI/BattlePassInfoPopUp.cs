namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class BattlePassInfoPopUp : BaseWindowWithData<BattlePassInfoPopUpData>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IConfigMission, Boolean> <>9__13_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <OnOpen>b__13_0(IConfigMission m) { }

	}

	private const string rewardFormat = "x{0}"; //Field offset: 0x0
	[SerializeField]
	[Space]
	private EffectScroll scroll; //Field offset: 0x120
	[SerializeField]
	[Space]
	private TMP_Text regularRewardText; //Field offset: 0x128
	[SerializeField]
	private TMP_Text eliteRewardText; //Field offset: 0x130
	[SerializeField]
	private TMP_Text heroRewardText; //Field offset: 0x138
	[SerializeField]
	private TMP_Text premiumRewardText; //Field offset: 0x140
	[SerializeField]
	[Space]
	private GameObject tournamentState; //Field offset: 0x148
	[SerializeField]
	private List<LiveOpsPlayerInfo> tournamentRewards; //Field offset: 0x150
	[SerializeField]
	private TMP_Text tournamentText; //Field offset: 0x158
	private IFeatureLiveOps _featureLiveOps; //Field offset: 0x160

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public BattlePassInfoPopUp() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

}

