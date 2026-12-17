namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class GuildWarResultLootPanel : BaseLootPanelWithoutScroll
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		[TupleElementNames(new IL2CPP_TYPE_STRING[] {"loot", "pos"})]
		public static Func<ValueTuple`2<IReadOnlyList`1<IDataModelItem>, Int32>, Int32> <>9__7_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <Setup>b__7_0(ValueTuple<IReadOnlyList`1<IDataModelItem>, Int32> tuple) { }

	}

	[SerializeField]
	[Space]
	private Sprite mvpGoldBackSprite; //Field offset: 0x60
	[SerializeField]
	private Sprite mvpSilverBackSprite; //Field offset: 0x68
	[SerializeField]
	private Sprite mvpBronzeBackSprite; //Field offset: 0x70
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0, 1, 1})]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"loot", "pos"})]
	private readonly Dictionary<GuildWarReward, ValueTuple`2<IReadOnlyList`1<IDataModelItem>, Int32>> _mvpLoot; //Field offset: 0x78
	private readonly string _mvpTextFormat; //Field offset: 0x80

	public float RectHeight
	{
		 get { } //Length: 36
	}

	public GuildWarResultLootPanel() { }

	public void AddGuildWarMvpLoot(IReadOnlyList<IDataModelItem> loot, GuildWarReward guildWarReward, int position) { }

	private void CheckMvp(GuildWarReward rewardType, int pos, out string mvpText, out Sprite mvpBackSprite) { }

	public float get_RectHeight() { }

	public virtual void ResetElement() { }

	public void Setup() { }

}

