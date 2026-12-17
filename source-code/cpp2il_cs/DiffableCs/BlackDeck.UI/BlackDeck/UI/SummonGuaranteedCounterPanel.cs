namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class SummonGuaranteedCounterPanel : BaseElement
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDataSummonItem, SummonRarityType> <>9__7_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal SummonRarityType <Setup>b__7_0(IDataSummonItem x) { }

	}

	[SerializeField]
	private RectTransform panelRect; //Field offset: 0x30
	[SerializeField]
	[Space]
	private GameObject unitSeparator; //Field offset: 0x38
	[SerializeField]
	private GameObject heroSeparator; //Field offset: 0x40
	private readonly List<SummonGuaranteedCounterItem> _items; //Field offset: 0x48
	private IFeatureLiveOps _featureLiveOps; //Field offset: 0x50
	private IFeatureSummon _featureSummon; //Field offset: 0x58

	public SummonGuaranteedCounterPanel() { }

	private void DisableSeparators() { }

	public virtual void ResetElement() { }

	public void Setup(string summonType) { }

}

