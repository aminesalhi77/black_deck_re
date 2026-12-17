namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public sealed class LootGroupInfoPopUp : InfoPopUp
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IGameItemWeight, Single> <>9__8_0; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IGameItemWeight, Int32> <>9__8_1; //Field offset: 0x10
		[Nullable(0)]
		public static Func<IGameItemWeight, Int32> <>9__8_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal float <Setup>b__8_0(IGameItemWeight v) { }

		[NullableContext(0)]
		internal int <Setup>b__8_1(IGameItemWeight v) { }

		[NullableContext(0)]
		internal int <Setup>b__8_2(IGameItemWeight v) { }

	}

	private const string CHANCE_FORMAT = "{0}%"; //Field offset: 0x0
	private const string DROP_INTERVAL_FORMAT = "x{0}-{1}"; //Field offset: 0x0
	private const string DROP_SINGLE_FORMAT = "x{0}"; //Field offset: 0x0
	private const string SPRITE_FORMAT = "{0}FragmentIcon"; //Field offset: 0x0
	[SerializeField]
	private RectTransform chancePanelRect; //Field offset: 0x1B8
	private readonly List<FragmentInfoChanceItem> _chanceItems; //Field offset: 0x1C0
	private readonly Dictionary<String, List`1<IGameItemWeight>> _dropsDict; //Field offset: 0x1C8

	public LootGroupInfoPopUp() { }

	protected virtual void ResetWindow() { }

	public void Setup(IReadOnlyList<IGameItemWeight> items, string infoKey) { }

}

