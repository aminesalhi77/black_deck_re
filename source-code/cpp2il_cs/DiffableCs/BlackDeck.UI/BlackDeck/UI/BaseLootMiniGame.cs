namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class BaseLootMiniGame : PoolElement, ITutorialDataMiniGame
{
	[CompilerGenerated]
	private struct <PlayDeathFX>d__30 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BaseLootMiniGame <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Header("Base")]
	[SerializeField]
	private DownloadImage _image; //Field offset: 0x50
	[SerializeField]
	protected CanvasGroup _rootPanel; //Field offset: 0x58
	[SerializeField]
	private DefaultButton _button; //Field offset: 0x60
	[SerializeField]
	private ParticlePlay _deathParticles; //Field offset: 0x68
	protected IConfigLootMiniGame _config; //Field offset: 0x70
	private Tween rootPanelFadeTween; //Field offset: 0x78
	private Tween rootPanelScaleTween; //Field offset: 0x80
	private Vector2 _startAnchorMin; //Field offset: 0x88
	private Vector2 _startAnchorMax; //Field offset: 0x90
	private Vector3 _startRootPanelLocalPosition; //Field offset: 0x98
	private Quaternion _startRootPanelQuaternion; //Field offset: 0xA4
	private Vector3 _startRootPanelLocalScale; //Field offset: 0xB4
	private float _startRootPanelAlpha; //Field offset: 0xC0
	private Action<BaseLootMiniGame> _onClick; //Field offset: 0xC8
	[CompilerGenerated]
	private RectTransform <RectTransform>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private Action <OnHide>k__BackingField; //Field offset: 0xD8

	public IConfigLootFactorMiniGame LootFactor
	{
		 get { } //Length: 164
	}

	public override Action OnHide
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public private RectTransform RectTransform
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public string TransformationImage
	{
		 get { } //Length: 164
	}

	public BaseLootMiniGame() { }

	private void ClickHandler() { }

	public IConfigLootFactorMiniGame get_LootFactor() { }

	[CompilerGenerated]
	public override Action get_OnHide() { }

	[CompilerGenerated]
	public RectTransform get_RectTransform() { }

	public string get_TransformationImage() { }

	public void Hide() { }

	public virtual void OnCreate() { }

	[AsyncStateMachine(typeof(<PlayDeathFX>d__30))]
	public UniTask PlayDeathFX(CancellationToken token) { }

	public virtual void ResetElement() { }

	[CompilerGenerated]
	public override void set_OnHide(Action value) { }

	[CompilerGenerated]
	private void set_RectTransform(RectTransform value) { }

	public void Setup(IConfigLootMiniGame config, Action<BaseLootMiniGame> onClick) { }

	protected override void SetupConfig() { }

}

