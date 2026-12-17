namespace Sentry.Unity;

[AddComponentMenu(null)]
[Nullable(0)]
[NullableContext(2)]
public class SentryMonoBehaviour : MonoBehaviour
{
	private static SentryMonoBehaviour _instance; //Field offset: 0x0
	[CompilerGenerated]
	private Action ApplicationResuming; //Field offset: 0x20
	[CompilerGenerated]
	private Action ApplicationPausing; //Field offset: 0x28
	internal bool _isRunning; //Field offset: 0x30
	private IApplication _application; //Field offset: 0x38

	public event Action ApplicationPausing
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	public event Action ApplicationResuming
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	[Nullable(1)]
	internal IApplication Application
	{
		[NullableContext(1)]
		internal get { } //Length: 116
		[NullableContext(1)]
		internal set { } //Length: 8
	}

	[Nullable(1)]
	public static SentryMonoBehaviour Instance
	{
		[NullableContext(1)]
		 get { } //Length: 288
	}

	public SentryMonoBehaviour() { }

	[CompilerGenerated]
	public void add_ApplicationPausing(Action value) { }

	[CompilerGenerated]
	public void add_ApplicationResuming(Action value) { }

	private void Awake() { }

	public void FinishAwakeSpan() { }

	[NullableContext(1)]
	internal IApplication get_Application() { }

	[NullableContext(1)]
	public static SentryMonoBehaviour get_Instance() { }

	internal void OnApplicationFocus(bool hasFocus) { }

	internal void OnApplicationPause(bool pauseStatus) { }

	private void OnApplicationQuit() { }

	[CompilerGenerated]
	public void remove_ApplicationPausing(Action value) { }

	[CompilerGenerated]
	public void remove_ApplicationResuming(Action value) { }

	[NullableContext(1)]
	internal void set_Application(IApplication value) { }

	[NullableContext(1)]
	public void StartAwakeSpan(MonoBehaviour monoBehaviour) { }

	public void UpdatePauseStatus(bool paused) { }

}

