namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class PackageLootPanel : PoolElement
{
	[CompilerGenerated]
	private struct <SetupAsync>d__17 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x10
		[Nullable(0)]
		public PackageLootPanel <>4__this; //Field offset: 0x18
		private Awaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const float LargeImageScaleFactor = 1.36; //Field offset: 0x0
	private const float SmallImageScaleFactor = 1.7; //Field offset: 0x0
	private const float LargeImageSizeThreshold = 512; //Field offset: 0x0
	[SerializeField]
	private TMP_Text description; //Field offset: 0x50
	[SerializeField]
	private DownloadImage image; //Field offset: 0x58
	[SerializeField]
	private Transform lootParent; //Field offset: 0x60
	[SerializeField]
	private EffectScroll scroll; //Field offset: 0x68
	[SerializeField]
	private ParticleSystem particleSystem; //Field offset: 0x70
	private IAssets _assets; //Field offset: 0x78
	private CancellationToken _token; //Field offset: 0x80
	private IFeaturePackage _featurePackage; //Field offset: 0x88
	private readonly List<IPoolElement> _lootItems; //Field offset: 0x90

	public PackageLootPanel() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	private void ResetParticleSystem() { }

	public void Setup(IReadOnlyList<IDataModelItem> loot, string icon, string descriptionText, MinMaxGradient color, bool needAnimation) { }

	[AsyncStateMachine(typeof(<SetupAsync>d__17))]
	private UniTaskVoid SetupAsync(CancellationToken token) { }

	private void SetupImage(string packageId) { }

	private void SetupLoot(IReadOnlyList<IDataModelItem> loot, bool needAnimation) { }

	private void UpdateImageScale() { }

	public void UpdateLoot(IReadOnlyList<IDataModelItem> loot, bool needAnimation) { }

}

