namespace CodeStage.AntiCheat.Detectors;

[AddComponentMenu("Code Stage/Anti-Cheat Toolkit/Speed Hack Detector")]
[DisallowMultipleComponent]
[HelpURL("http://codestage.net/uas_files/actk/api/class_code_stage_1_1_anti_cheat_1_1_detectors_1_1_speed_hack_detector.html")]
[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class SpeedHackDetector : ACTkDetectorBase<SpeedHackDetector>
{
	public const string ComponentName = "Speed Hack Detector"; //Field offset: 0x0
	internal const string FinalLogPrefix = "[ACTk] Speed Hack Detector: "; //Field offset: 0x0
	[Tooltip("Time (in seconds) between detector checks.")]
	public float interval; //Field offset: 0x4C
	[Range(0.05, 5)]
	[Tooltip("Allowed speed multiplier threshold. Do not set to too low values (e.g. 0 or 0.00*) since there are timer fluctuations on different hardware.")]
	public float threshold; //Field offset: 0x50
	[Tooltip("Maximum false positives count allowed before registering speed hack.")]
	public byte maxFalsePositives; //Field offset: 0x54
	[Tooltip("Amount of sequential successful checks before clearing internal false positives counter.\nSet 0 to disable Cool Down feature.")]
	public int coolDown; //Field offset: 0x58
	private byte currentFalsePositives; //Field offset: 0x5C
	private int currentCooldownShots; //Field offset: 0x60
	private long previousReliableTicks; //Field offset: 0x68
	private long previousVulnerableEnvironmentTicks; //Field offset: 0x70
	private long previousVulnerableRealtimeTicks; //Field offset: 0x78

	private SpeedHackDetector() { }

	public static SpeedHackDetector AddToSceneOrGetExisting() { }

	public static void Dispose() { }

	protected virtual string GetComponentName() { }

	private void OnApplicationPause(bool pause) { }

	private void ResetLastTicks() { }

	public static SpeedHackDetector StartDetection() { }

	public static SpeedHackDetector StartDetection(Action callback) { }

	public static SpeedHackDetector StartDetection(Action callback, float interval) { }

	public static SpeedHackDetector StartDetection(Action callback, float interval, byte maxFalsePositives) { }

	public static SpeedHackDetector StartDetection(Action callback, float interval, byte maxFalsePositives, int coolDown) { }

	protected virtual void StartDetectionAutomatically() { }

	private SpeedHackDetector StartDetectionInternal(Action callback, float checkInterval, byte falsePositives, int shotsTillCooldown) { }

	public static void StopDetection() { }

	private void Update() { }

}

