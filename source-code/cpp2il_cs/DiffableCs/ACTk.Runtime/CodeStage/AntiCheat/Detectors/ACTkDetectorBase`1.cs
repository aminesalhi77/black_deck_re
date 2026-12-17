namespace CodeStage.AntiCheat.Detectors;

[AddComponentMenu(null)]
[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public abstract class ACTkDetectorBase : KeepAliveBehaviour<T>
{
	protected const string MenuPath = "Code Stage/Anti-Cheat Toolkit/"; //Field offset: 0x0
	[Tooltip("Automatically start detector. Detection Event will be called on detection.")]
	public bool autoStart; //Field offset: 0x0
	[Tooltip("Automatically dispose Detector after firing callback.")]
	public bool autoDispose; //Field offset: 0x0
	[CompilerGenerated]
	private Action CheatDetected; //Field offset: 0x0
	[CompilerGenerated]
	private bool <IsCheatDetected>k__BackingField; //Field offset: 0x0
	[SerializeField]
	protected UnityEvent detectionEvent; //Field offset: 0x0
	[SerializeField]
	protected bool detectionEventHasListener; //Field offset: 0x0
	protected bool started; //Field offset: 0x0
	protected bool isRunning; //Field offset: 0x0

	public event Action CheatDetected
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public bool IsCheatDetected
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public bool IsRunning
	{
		 get { } //Length: 8
	}

	public bool IsStarted
	{
		 get { } //Length: 8
	}

	protected ACTkDetectorBase`1() { }

	[CompilerGenerated]
	public void add_CheatDetected(Action value) { }

	protected override bool DetectorHasCallbacks() { }

	[CompilerGenerated]
	public bool get_IsCheatDetected() { }

	public bool get_IsRunning() { }

	public bool get_IsStarted() { }

	private void OnApplicationQuit() { }

	internal override void OnCheatingDetected() { }

	protected virtual void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	protected override void PauseDetector() { }

	[CompilerGenerated]
	public void remove_CheatDetected(Action value) { }

	protected override bool ResumeDetector() { }

	[CompilerGenerated]
	protected void set_IsCheatDetected(bool value) { }

	protected virtual void Start() { }

	protected abstract void StartDetectionAutomatically() { }

	protected override void StopDetectionInternal() { }

}

