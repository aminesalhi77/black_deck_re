namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class PackagePossibleLootPopUp : BaseWindowWithData<LeaguePossibleLootPopUpData>, IGuildWindow
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_0
	{
		[Nullable(0)]
		public IDataModelItem item; //Field offset: 0x10

		public <>c__DisplayClass17_0() { }

		[NullableContext(0)]
		internal bool <GenerateLoot>b__0(ValueTuple<IDataModelItem, Int32, Int32> pair) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass17_1
	{
		[Nullable(0)]
		public IDataModelItem item; //Field offset: 0x10

		public <>c__DisplayClass17_1() { }

		[NullableContext(0)]
		internal bool <GenerateLoot>b__1(ValueTuple<IDataModelItem, Int32, Int32> pair) { }

	}

	[CompilerGenerated]
	private struct <SetupAsync>d__16 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x10
		[Nullable(0)]
		public PackagePossibleLootPopUp <>4__this; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[NullableContext(0)]
	private class SetInfo
	{
		public int MinRank; //Field offset: 0x10
		public int MaxRank; //Field offset: 0x14

		public SetInfo() { }

	}

	[SerializeField]
	private TMP_Text label; //Field offset: 0x120
	[SerializeField]
	private TMP_Text description; //Field offset: 0x128
	[SerializeField]
	private DownloadImage image; //Field offset: 0x130
	[SerializeField]
	private GameObject additionalIconState; //Field offset: 0x138
	[SerializeField]
	private DownloadImage additionalIcon; //Field offset: 0x140
	[SerializeField]
	private Transform lootParent; //Field offset: 0x148
	[SerializeField]
	private ParticleSystem particleSystem; //Field offset: 0x150
	[SerializeField]
	private EffectScroll scroll; //Field offset: 0x158
	private IFeaturePackage _featurePackage; //Field offset: 0x160
	private IFeatureRewards _featureRewards; //Field offset: 0x168
	private IFeaturePossibleLoot _featurePossibleLoot; //Field offset: 0x170
	private readonly List<PackagePossibleLoot> _lootItems; //Field offset: 0x178

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public PackagePossibleLootPopUp() { }

	private void GenerateLoot(ILootPackage lootPackage, string poolTag) { }

	public virtual WindowType get_WindowType() { }

	protected virtual void OnOpen() { }

	protected virtual void ResetWindow() { }

	[AsyncStateMachine(typeof(<SetupAsync>d__16))]
	private UniTaskVoid SetupAsync(CancellationToken token) { }

}

