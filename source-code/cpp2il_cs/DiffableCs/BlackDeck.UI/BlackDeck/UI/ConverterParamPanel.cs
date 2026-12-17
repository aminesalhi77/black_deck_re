namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ConverterParamPanel : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IConfigConverterItem, Int32> <>9__1_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <Setup>b__1_0(IConfigConverterItem i) { }

	}

	[SerializeField]
	private List<LootItem> lootItems; //Field offset: 0x30

	public ConverterParamPanel() { }

	public virtual void ResetElement() { }

	public void Setup(IReadOnlyList<IConfigConverterItem> items) { }

}

