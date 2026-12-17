namespace CodeStage.AntiCheat.Detectors;

[AddComponentMenu("Code Stage/Anti-Cheat Toolkit/Injection Detector")]
[DisallowMultipleComponent]
[HelpURL("http://codestage.net/uas_files/actk/api/class_code_stage_1_1_anti_cheat_1_1_detectors_1_1_injection_detector.html")]
[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class InjectionDetector : ACTkDetectorBase<InjectionDetector>
{
	[NullableContext(0)]
	internal sealed class InjectionDetectedEventHandler : MulticastDelegate
	{

		public InjectionDetectedEventHandler(object object, IntPtr method) { }

		public override IAsyncResult BeginInvoke(string reason, AsyncCallback callback, object object) { }

		public override void EndInvoke(IAsyncResult result) { }

		[NullableContext(1)]
		public override void Invoke(string reason) { }

	}

	public const string ComponentName = "Injection Detector"; //Field offset: 0x0
	internal const string FinalLogPrefix = "[ACTk] Injection Detector: "; //Field offset: 0x0

	public InjectionDetector() { }

	public static InjectionDetector AddToSceneOrGetExisting() { }

	public static void Dispose() { }

	protected virtual string GetComponentName() { }

	public static void StartDetection() { }

	public static void StartDetection(Action<String> callback) { }

	protected virtual void StartDetectionAutomatically() { }

	public static void StopDetection() { }

}

