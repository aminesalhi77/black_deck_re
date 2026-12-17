namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class CardMahjong : BaseElement
{
	[CompilerGenerated]
	private struct <Kill>d__36 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public int damage; //Field offset: 0x18
		[Nullable(0)]
		public CardMahjong <>4__this; //Field offset: 0x20
		public CancellationToken token; //Field offset: 0x28
		private Awaiter <>u__1; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[SerializeField]
	private float flipDuration; //Field offset: 0x30
	[SerializeField]
	private Image cardBack; //Field offset: 0x38
	[SerializeField]
	private CardMiniGame cardMiniGame; //Field offset: 0x40
	[SerializeField]
	private CardBooster cardBooster; //Field offset: 0x48
	[SerializeField]
	private CardMahjong[] previousCards; //Field offset: 0x50
	private float _startCardBackAlpha; //Field offset: 0x58
	private Quaternion _startLocalRotation; //Field offset: 0x5C
	private Tween _cardBackTween; //Field offset: 0x70
	private Tween _flipCardTween; //Field offset: 0x78
	[CompilerGenerated]
	private IConfigLootFactorMiniGame <BusterConfig>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private bool <IsBooster>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private bool <IsDead>k__BackingField; //Field offset: 0x89
	[CompilerGenerated]
	private bool <IsCardOpen>k__BackingField; //Field offset: 0x8A
	[CompilerGenerated]
	private IConfigCardMiniGame <Config>k__BackingField; //Field offset: 0x90
	public Action<CardMahjong> _onClick; //Field offset: 0x98

	public private IConfigLootFactorMiniGame BusterConfig
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public CardMiniGame CardMiniGame
	{
		 get { } //Length: 8
	}

	public private IConfigCardMiniGame Config
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private bool IsBooster
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public private bool IsCardOpen
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public private bool IsDead
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public CardMahjong() { }

	public void Dissolve() { }

	private void FlipCard() { }

	[CompilerGenerated]
	public IConfigLootFactorMiniGame get_BusterConfig() { }

	public CardMiniGame get_CardMiniGame() { }

	[CompilerGenerated]
	public IConfigCardMiniGame get_Config() { }

	[CompilerGenerated]
	public bool get_IsBooster() { }

	[CompilerGenerated]
	public bool get_IsCardOpen() { }

	[CompilerGenerated]
	public bool get_IsDead() { }

	[AsyncStateMachine(typeof(<Kill>d__36))]
	public UniTask Kill(int damage, CancellationToken token) { }

	private void OnCardClick(CardMiniGame card) { }

	public virtual void OnCreate() { }

	private void OnDrawGizmos() { }

	public virtual void ResetElement() { }

	[CompilerGenerated]
	private void set_BusterConfig(IConfigLootFactorMiniGame value) { }

	[CompilerGenerated]
	private void set_Config(IConfigCardMiniGame value) { }

	[CompilerGenerated]
	private void set_IsBooster(bool value) { }

	[CompilerGenerated]
	private void set_IsCardOpen(bool value) { }

	[CompilerGenerated]
	private void set_IsDead(bool value) { }

	public void SetupCard(IConfigCardMiniGame cardConfig, Action<CardMahjong> onClick) { }

	public bool TryFlipCard() { }

}

