namespace CodeStage.AntiCheat.Detectors;

[AddComponentMenu("Code Stage/Anti-Cheat Toolkit/Obscured Cheating Detector")]
[DisallowMultipleComponent]
[HelpURL("http://codestage.net/uas_files/actk/api/class_code_stage_1_1_anti_cheat_1_1_detectors_1_1_obscured_cheating_detector.html")]
[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class ObscuredCheatingDetector : ACTkDetectorBase<ObscuredCheatingDetector>
{
	public const string ComponentName = "Obscured Cheating Detector"; //Field offset: 0x0
	internal const string FinalLogPrefix = "[ACTk] Obscured Cheating Detector: "; //Field offset: 0x0
	[Tooltip("Max allowed difference between encrypted and fake values in ObscuredDouble. Increase in case of false positives.")]
	public double doubleEpsilon; //Field offset: 0x50
	[Tooltip("Max allowed difference between encrypted and fake values in ObscuredFloat. Increase in case of false positives.")]
	public float floatEpsilon; //Field offset: 0x58
	[Tooltip("Max allowed difference between encrypted and fake values in ObscuredVector2. Increase in case of false positives.")]
	public float vector2Epsilon; //Field offset: 0x5C
	[Tooltip("Max allowed difference between encrypted and fake values in ObscuredVector3. Increase in case of false positives.")]
	public float vector3Epsilon; //Field offset: 0x60
	[Tooltip("Max allowed difference between encrypted and fake values in ObscuredQuaternion. Increase in case of false positives.")]
	public float quaternionEpsilon; //Field offset: 0x64

	internal static bool ExistsAndIsRunning
	{
		internal get { } //Length: 200
	}

	private ObscuredCheatingDetector() { }

	public static ObscuredCheatingDetector AddToSceneOrGetExisting() { }

	public static void Dispose() { }

	internal static bool get_ExistsAndIsRunning() { }

	protected virtual string GetComponentName() { }

	public static ObscuredCheatingDetector StartDetection() { }

	public static ObscuredCheatingDetector StartDetection(Action callback) { }

	protected virtual void StartDetectionAutomatically() { }

	private ObscuredCheatingDetector StartDetectionInternal(Action callback) { }

	public static void StopDetection() { }

}

