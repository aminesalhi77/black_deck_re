namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class PossibleLootPanel : PoolElement
{
	[CompilerGenerated]
	private struct <SetupAsync>d__13 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskVoidMethodBuilder <>t__builder; //Field offset: 0x8
		public CancellationToken token; //Field offset: 0x10
		[Nullable(0)]
		public PossibleLootPanel <>4__this; //Field offset: 0x18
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
	private readonly List<IPoolElement> _lootItems; //Field offset: 0x88

	public PossibleLootPanel() { }

	public virtual void OnCreate() { }

	public virtual void ResetElement() { }

	private void ResetParticleSystem() { }

	public void Setup(IReadOnlyList<IDataModelItem> loot, string icon, string descriptionText, MinMaxGradient color) { }

	[AsyncStateMachine(typeof(<SetupAsync>d__13))]
	private UniTaskVoid SetupAsync(CancellationToken token) { }

	private void SetupLoot(IReadOnlyList<IDataModelItem> loot) { }

}

