namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BeStrongerPopup : BaseWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IDataModelEquipment, Int32> <>9__14_1; //Field offset: 0x8
		[Nullable(0)]
		public static Func<IDeckCard, Int32> <>9__14_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal int <OnOpen>b__14_0(IDeckCard card) { }

		[NullableContext(0)]
		internal int <OnOpen>b__14_1(IDataModelEquipment equipment) { }

	}

	[SerializeField]
	private GameObject upgradeArtifactsGo; //Field offset: 0x118
	[SerializeField]
	private Transform upgradeArtifactsRoot; //Field offset: 0x120
	[SerializeField]
	private DefaultButton summonButton; //Field offset: 0x128
	[SerializeField]
	private DefaultButton upgradeButton; //Field offset: 0x130
	private IFeatureCardCollection _featureCardCollection; //Field offset: 0x138
	private IFeatureSummon _featureSummon; //Field offset: 0x140
	private IFeatureRank _featureRank; //Field offset: 0x148
	private readonly List<CardUIUpgradeArtifactsItem> _items; //Field offset: 0x150

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public BeStrongerPopup() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnCreate() { }

	public void OnDestroy() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

	private void SummonClickHandler() { }

	private void UpgradeClickHandler() { }

}

