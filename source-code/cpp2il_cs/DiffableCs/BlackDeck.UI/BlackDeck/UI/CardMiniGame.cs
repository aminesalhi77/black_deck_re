namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CardMiniGame : PoolElement, ITutorialDataMiniGame
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass72_0
	{
		[Nullable(0)]
		public Sequence sequence; //Field offset: 0x10

		public <>c__DisplayClass72_0() { }

		internal bool <ShowDamage>b__0() { }

	}

	[CompilerGenerated]
	private struct <MoveToCenter>d__77 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public CardMiniGame <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <PlayDeathFX>d__75 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public CardMiniGame <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <PlayDissolveFX>d__78 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public CardMiniGame <>4__this; //Field offset: 0x18
		private TaskAwaiter <>u__1; //Field offset: 0x20

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <PlayTransformation>d__76 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public CardMiniGame <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public string targetImage; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <ShowDamage>d__72 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public CardMiniGame <>4__this; //Field offset: 0x18
		public int damage; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <UpdatePower>d__70 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public CardMiniGame <>4__this; //Field offset: 0x18
		public LootFactorType factorType; //Field offset: 0x20
		public int factorValue; //Field offset: 0x24
		public CancellationToken token; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const float SELECT_SPEED = 10; //Field offset: 0x0
	[Header("Controller")]
	[SerializeField]
	private DownloadImage _cardImage; //Field offset: 0x50
	[SerializeField]
	private CanvasGroup _rootPanel; //Field offset: 0x58
	[SerializeField]
	private TextMeshProUGUI _powerText; //Field offset: 0x60
	[SerializeField]
	private CanvasGroup _takeDamagePanel; //Field offset: 0x68
	[SerializeField]
	private TextMeshProUGUI _takeDamageText; //Field offset: 0x70
	[SerializeField]
	private CanvasGroup _skullPanel; //Field offset: 0x78
	[SerializeField]
	private CanvasGroup _lightPanel; //Field offset: 0x80
	[SerializeField]
	private CanvasGroup _borderPanel; //Field offset: 0x88
	[SerializeField]
	private CanvasGroup _infoPanel; //Field offset: 0x90
	[SerializeField]
	private DefaultButton _button; //Field offset: 0x98
	[Header("Effects")]
	[SerializeField]
	private ParticlePlay _damageParticles; //Field offset: 0xA0
	[SerializeField]
	private ParticlePlay _deathParticles; //Field offset: 0xA8
	[SerializeField]
	private ParticlePlay _transformationParticles; //Field offset: 0xB0
	[SerializeField]
	private ParticlePlay _boostParticles; //Field offset: 0xB8
	[SerializeField]
	private ParticlePlay _deBoostParticles; //Field offset: 0xC0
	private IConfigCardMiniGame _config; //Field offset: 0xC8
	private int _power; //Field offset: 0xD0
	private Material _imageMaterial; //Field offset: 0xD8
	private Tween _skullTween; //Field offset: 0xE0
	private Tween _lightTween; //Field offset: 0xE8
	private Tween _imageMaterialTween; //Field offset: 0xF0
	private Tween rootPanelFadeTween; //Field offset: 0xF8
	private Tween rootPanelMoveYTween; //Field offset: 0x100
	private Vector2 _startAnchorMin; //Field offset: 0x108
	private Vector2 _startAnchorMax; //Field offset: 0x110
	private Vector2 _startSizeDelta; //Field offset: 0x118
	private Vector2 _startLocalScale; //Field offset: 0x120
	private Quaternion _startQuaternion; //Field offset: 0x128
	private float _startRootPanelAlpha; //Field offset: 0x138
	private Vector2 _startRootPanelPosition; //Field offset: 0x13C
	private float _startLightPanelAlpha; //Field offset: 0x144
	private float _startTakeDamagePanelAlpha; //Field offset: 0x148
	private Vector2 _startTakeDamagePanelLocalScale; //Field offset: 0x14C
	private readonly int _effectAmount; //Field offset: 0x154
	[CompilerGenerated]
	private Action <OnHide>k__BackingField; //Field offset: 0x158
	private Action<CardMiniGame> _onClick; //Field offset: 0x160
	[CompilerGenerated]
	private bool <IsEnemy>k__BackingField; //Field offset: 0x168

	private string CardImage
	{
		private set { } //Length: 76
	}

	public IConfigCardMiniGame Config
	{
		 get { } //Length: 8
	}

	public private bool IsEnemy
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	private bool IsGrayScale
	{
		private get { } //Length: 160
		private set { } //Length: 48
	}

	public bool IsGrayScaleAnimate
	{
		 set { } //Length: 204
	}

	public bool IsLightActive
	{
		 set { } //Length: 44
	}

	public bool IsLightActiveAnimate
	{
		 set { } //Length: 152
	}

	public bool IsSkullActive
	{
		 set { } //Length: 76
	}

	public bool IsSkullActiveAnimate
	{
		 set { } //Length: 172
	}

	public IEnumerable<IConfigLootMiniGame> Loots
	{
		 get { } //Length: 164
	}

	public override Action OnHide
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public private int Power
	{
		 get { } //Length: 8
		private set { } //Length: 76
	}

	public CardMiniGame() { }

	[CompilerGenerated]
	private bool <MoveToCenter>b__77_0() { }

	private void ClickHandler() { }

	public IConfigCardMiniGame get_Config() { }

	[CompilerGenerated]
	public bool get_IsEnemy() { }

	private bool get_IsGrayScale() { }

	public IEnumerable<IConfigLootMiniGame> get_Loots() { }

	[CompilerGenerated]
	public override Action get_OnHide() { }

	public int get_Power() { }

	public void Hide() { }

	[AsyncStateMachine(typeof(<MoveToCenter>d__77))]
	public UniTask MoveToCenter(CancellationToken token) { }

	public virtual void OnCreate() { }

	public void PlayDamageFX() { }

	[AsyncStateMachine(typeof(<PlayDeathFX>d__75))]
	public UniTask PlayDeathFX(CancellationToken token) { }

	[AsyncStateMachine(typeof(<PlayDissolveFX>d__78))]
	public UniTask PlayDissolveFX() { }

	[AsyncStateMachine(typeof(<PlayTransformation>d__76))]
	public UniTask PlayTransformation(string targetImage, CancellationToken token) { }

	public void Reset() { }

	public virtual void ResetElement() { }

	private void set_CardImage(string value) { }

	[CompilerGenerated]
	private void set_IsEnemy(bool value) { }

	private void set_IsGrayScale(bool value) { }

	public void set_IsGrayScaleAnimate(bool value) { }

	public void set_IsLightActive(bool value) { }

	public void set_IsLightActiveAnimate(bool value) { }

	public void set_IsSkullActive(bool value) { }

	public void set_IsSkullActiveAnimate(bool value) { }

	[CompilerGenerated]
	public override void set_OnHide(Action value) { }

	private void set_Power(int value) { }

	public void Setup(IConfigCardMiniGame config, BattleTeamType teamType, Action<CardMiniGame> onClick = null) { }

	private void SetupFromConfig() { }

	[AsyncStateMachine(typeof(<ShowDamage>d__72))]
	public UniTask ShowDamage(int damage, CancellationToken token) { }

	public UniTask UpdatePower(IConfigLootFactorMiniGame factor, CancellationToken token) { }

	[AsyncStateMachine(typeof(<UpdatePower>d__70))]
	public UniTask UpdatePower(LootFactorType factorType, int factorValue, CancellationToken token) { }

}

