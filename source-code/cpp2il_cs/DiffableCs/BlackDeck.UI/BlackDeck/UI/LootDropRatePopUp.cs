namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class LootDropRatePopUp : BaseWindowWithData<LootDropRatePopUpData>, ISubWindow
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<IGameItemWeight, IDataLootConfig> <>9__19_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal IDataLootConfig <CreateLoot>b__19_0(IGameItemWeight item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass19_0
	{
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public HashSet<String> hashSet; //Field offset: 0x10

		public <>c__DisplayClass19_0() { }

		internal bool <CreateLoot>b__1(IDataModelItem x) { }

	}

	private readonly List<IPoolElement> _poolElements; //Field offset: 0x120
	[SerializeField]
	private DownloadImage icon; //Field offset: 0x128
	[SerializeField]
	private ParticleSystem shineEffect; //Field offset: 0x130
	[SerializeField]
	[Space]
	private TMP_Text price; //Field offset: 0x138
	[SerializeField]
	private TMP_Text header; //Field offset: 0x140
	[SerializeField]
	private TMP_Text description; //Field offset: 0x148
	[SerializeField]
	[Space]
	private RectTransform lootContainer; //Field offset: 0x150
	[SerializeField]
	private Table probabilityTable; //Field offset: 0x158
	[SerializeField]
	[Space]
	private AdButtonView adButtonView; //Field offset: 0x160
	private IFeatureShopPacks _featureShopPacks; //Field offset: 0x168
	private IFeatureAdRewards _featureAdRewards; //Field offset: 0x170
	private IFeatureTimer _featureTimer; //Field offset: 0x178

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public LootDropRatePopUp() { }

	private void CreateLoot(IEnumerable<IGameItemWeight> gameItemsWeight) { }

	private void CreateProbabilityTable(IEnumerable<IGameItemWeight> gameItemsWeight) { }

	public virtual WindowType get_WindowType() { }

	private void InitWindow(string packageId) { }

	public void OnAdButtonClick() { }

	public void OnBuyButtonClick() { }

	protected virtual void OnOpen() { }

	private void OnTimerUpdatedHandler() { }

	protected virtual void ResetWindow() { }

	private void SetShineEffectColor(Color color) { }

	private string TableLocalize(string key) { }

}

