namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
[RequireComponent(typeof(RectTransform))]
public class ParticlePlay : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		public bool isWait; //Field offset: 0x10

		public <>c__DisplayClass23_0() { }

		internal void <PlayAllAsync>b__0() { }

		internal bool <PlayAllAsync>b__1() { }

	}

	[CompilerGenerated]
	private struct <PlayAllAsync>d__23 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncUniTaskMethodBuilder <>t__builder; //Field offset: 0x8
		[Nullable(0)]
		public ParticlePlay <>4__this; //Field offset: 0x18
		public CancellationToken token; //Field offset: 0x20
		private Awaiter <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[Header("FX")]
	[SerializeField]
	private List<ParticleSystem> particleFX; //Field offset: 0x20
	[Header("Disable")]
	[SerializeField]
	private bool disable; //Field offset: 0x28
	[SerializeField]
	private float disableTime; //Field offset: 0x2C
	[Header("Destroy")]
	[SerializeField]
	private bool destroy; //Field offset: 0x30
	[SerializeField]
	private float destroyTime; //Field offset: 0x34
	private RectTransform _rectTransform; //Field offset: 0x38
	private readonly List<Action> _onDisable; //Field offset: 0x40
	private readonly List<Action> _onDestroy; //Field offset: 0x48
	private int _playCount; //Field offset: 0x50
	private bool _isInitialized; //Field offset: 0x54
	private List<Single> _speedParticleFX; //Field offset: 0x58
	private List<MainModule> _moduleParticleFX; //Field offset: 0x60

	public float DestroyTime
	{
		 get { } //Length: 8
	}

	public float DisableTime
	{
		 get { } //Length: 8
	}

	public IReadOnlyList<ParticleSystem> Particles
	{
		 get { } //Length: 8
	}

	public private RectTransform RectTransform
	{
		 get { } //Length: 24
		private set { } //Length: 8
	}

	public ParticlePlay() { }

	[CompilerGenerated]
	private void <Disable>b__26_0() { }

	[CompilerGenerated]
	private void <PlayAll>b__22_0() { }

	public void Destroy() { }

	public void Disable(float delay = 0) { }

	public float get_DestroyTime() { }

	public float get_DisableTime() { }

	public IReadOnlyList<ParticleSystem> get_Particles() { }

	public RectTransform get_RectTransform() { }

	private void Initialization() { }

	public void PlayAll(Action onDisable = null, Action onDestroy = null) { }

	[AsyncStateMachine(typeof(<PlayAllAsync>d__23))]
	public UniTask PlayAllAsync(CancellationToken token) { }

	private void set_RectTransform(RectTransform value) { }

	public void SetSpeedMultiply(float speedMultiply) { }

	public void StopAll(bool isClear = true) { }

}

