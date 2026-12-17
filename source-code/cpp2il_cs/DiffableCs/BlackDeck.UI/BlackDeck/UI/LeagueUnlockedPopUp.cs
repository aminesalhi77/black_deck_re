namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class LeagueUnlockedPopUp : BaseWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<Tween, Boolean> <>9__15_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal bool <ResetWindow>b__15_0(Tween tween) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		public Leagues leagueType; //Field offset: 0x10

		public <>c__DisplayClass14_0() { }

		[NullableContext(0)]
		internal bool <Setup>b__0(IConfigArenaLeague l) { }

	}

	[SerializeField]
	[Space]
	private CanvasGroup bg; //Field offset: 0x118
	[SerializeField]
	private CanvasGroup content; //Field offset: 0x120
	[SerializeField]
	[Space]
	private CanvasGroup league; //Field offset: 0x128
	[SerializeField]
	private RectTransform leagueRect; //Field offset: 0x130
	[SerializeField]
	[Space]
	private CanvasGroup fx; //Field offset: 0x138
	[SerializeField]
	private ParticlePlay particlePlay; //Field offset: 0x140
	[SerializeField]
	[Space]
	private TMP_Text cupsText; //Field offset: 0x148
	[SerializeField]
	private ArenaLeagueIcon leagueIcon; //Field offset: 0x150
	[SerializeField]
	private ArenaLeagueInfo arenaLeagueInfo; //Field offset: 0x158
	[SerializeField]
	private float leagueIconPositionY; //Field offset: 0x160
	private readonly List<Tween> _tweens; //Field offset: 0x168
	private Action _buttonAction; //Field offset: 0x170

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public LeagueUnlockedPopUp() { }

	public virtual WindowType get_WindowType() { }

	protected virtual void OnClose() { }

	protected virtual void ResetWindow() { }

	public void Setup(Leagues leagueType, Action buttonAction = null) { }

	private void Stage_1() { }

	private void Stage_2() { }

	private void Stage_3() { }

	private void Stage_4() { }

	private void Stage_5() { }

	private void StartAnimation() { }

}

