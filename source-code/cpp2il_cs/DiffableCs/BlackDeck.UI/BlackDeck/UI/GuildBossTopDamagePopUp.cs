namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class GuildBossTopDamagePopUp : BaseWindowWithData<GuildBossTopDamageWindowData>, IGuildWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<UserDamageInfo, Int64> <>9__10_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal long <UpdateInfo>b__10_0(UserDamageInfo u) { }

	}

	[SerializeField]
	private EffectScroll scroll; //Field offset: 0x120
	[SerializeField]
	private GameObject emptyState; //Field offset: 0x128
	[SerializeField]
	private Transform rootPanels; //Field offset: 0x130
	private IFeatureGuilds _featureGuilds; //Field offset: 0x138
	private readonly List<DamagePlayerInfo> _userPanels; //Field offset: 0x140

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public GuildBossTopDamagePopUp() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnCreate() { }

	private void OnGuildChanged(NetworkGuildInfo guildInfo) { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

	private void UpdateInfo() { }

}

