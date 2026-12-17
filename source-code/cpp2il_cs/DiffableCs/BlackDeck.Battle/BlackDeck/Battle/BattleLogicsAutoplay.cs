namespace BlackDeck.Battle;

[Nullable(0)]
[NullableContext(1)]
public class BattleLogicsAutoplay : IBattleLogicsAutoplay
{
	[CompilerGenerated]
	private struct <StartAutoplay>d__20 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public BattleLogicsAutoplay <>4__this; //Field offset: 0x18
		[Nullable(0)]
		private Awaiter<Boolean> <>u__1; //Field offset: 0x20
		private Awaiter <>u__2; //Field offset: 0x30

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private const int MAX_BATTLE_SPEED = 3; //Field offset: 0x0
	[CompilerGenerated]
	private Action OnBattleSpeedChanged; //Field offset: 0x10
	private readonly BattleLogics _controller; //Field offset: 0x18
	private bool _useX2SpeedByDefault; //Field offset: 0x20
	private int _defaultAutoPlayStartSpeed; //Field offset: 0x24
	private CancellationTokenSource _battleCancelationToken; //Field offset: 0x28
	private readonly IFeatureAutoGrinding _featureAutoGrinding; //Field offset: 0x30
	private readonly IFeatureSettings _featureSettings; //Field offset: 0x38
	private int _currentBattleSpeed; //Field offset: 0x40
	private UniTask _autoPlayTask; //Field offset: 0x48
	private bool _isCheatSpeedEnabled; //Field offset: 0x58
	[CompilerGenerated]
	private bool <AutoPlayEnable>k__BackingField; //Field offset: 0x59

	public override event Action OnBattleSpeedChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public private override bool AutoPlayEnable
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public BattleLogicsAutoplay(BattleLogics controller) { }

	[CompilerGenerated]
	private bool <StartAutoplay>b__20_0() { }

	[CompilerGenerated]
	private bool <StartAutoplay>b__20_1() { }

	[CompilerGenerated]
	private bool <StartAutoplay>b__20_2() { }

	[CompilerGenerated]
	public override void add_OnBattleSpeedChanged(Action value) { }

	public override void BlockAutoplay() { }

	public override void CancelAutoplay() { }

	[CompilerGenerated]
	public override bool get_AutoPlayEnable() { }

	public override int GetBattleSpeed() { }

	private int GetDisplayableSpeed(int battleSpeed) { }

	public override int GetDisplayableSpeed() { }

	public override void OnAutoplayButtonClick() { }

	public override void OnXSpeedButtonClick() { }

	[CompilerGenerated]
	public override void remove_OnBattleSpeedChanged(Action value) { }

	public override void Reset() { }

	public override void RestorePlayerSettings() { }

	[CompilerGenerated]
	private void set_AutoPlayEnable(bool value) { }

	public override void SetStateAutoplayButton(bool state, bool animation = true, bool sendAnalytics = true) { }

	private void SetStateSpeedButton(int battleSpeed, bool sendAnalytics = true) { }

	public void Setup() { }

	[AsyncStateMachine(typeof(<StartAutoplay>d__20))]
	private UniTask StartAutoplay() { }

	public override void StopAutoplay() { }

}

