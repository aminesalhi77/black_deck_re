namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CheatGuildWarWindow : BaseWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<NetworkGuildWarInfo, DateTime> <>9__8_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal DateTime <OnOpen>b__8_0(NetworkGuildWarInfo w) { }

	}

	[SerializeField]
	[Space]
	private TMP_Text guildIdText; //Field offset: 0x118
	[SerializeField]
	[Space]
	private ScrollRect scroll; //Field offset: 0x120
	private List<CheatGuildWarInfo> _cheatGuildWarInfos; //Field offset: 0x128
	private string _guildId; //Field offset: 0x130
	private IFeatureGuilds _featureGuilds; //Field offset: 0x138

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public CheatGuildWarWindow() { }

	public void CopyGuildId() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

}

