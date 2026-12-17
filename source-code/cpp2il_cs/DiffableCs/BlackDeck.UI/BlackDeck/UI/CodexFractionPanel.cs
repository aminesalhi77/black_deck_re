namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CodexFractionPanel : PoolElement
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDeckCard, RarityType> <>9__14_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal RarityType <OnButtonClick>b__14_0(IDeckCard c) { }

	}

	[SerializeField]
	private FractionIcon fractionIcon; //Field offset: 0x50
	[SerializeField]
	private TMP_Text fractionNameText; //Field offset: 0x58
	[SerializeField]
	private TMP_Text cardCounterText; //Field offset: 0x60
	[SerializeField]
	private Image background1; //Field offset: 0x68
	[SerializeField]
	private Image background2; //Field offset: 0x70
	[SerializeField]
	private GameObject alertState; //Field offset: 0x78
	[SerializeField]
	private GameObject gemAlert; //Field offset: 0x80
	[SerializeField]
	private ScaleAnim scaleAnim; //Field offset: 0x88
	[SerializeField]
	private List<Color> fractionColors; //Field offset: 0x90
	private FractionType _fraction; //Field offset: 0x98
	private IFeatureCodex _featureCodex; //Field offset: 0xA0
	private int _newCount; //Field offset: 0xA8

	public CodexFractionPanel() { }

	public void OnButtonClick() { }

	public virtual void OnCreate() { }

	internal void Setup(FractionType fraction) { }

}

