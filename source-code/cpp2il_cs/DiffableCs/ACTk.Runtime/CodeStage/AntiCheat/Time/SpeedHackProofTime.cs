namespace CodeStage.AntiCheat.Time;

[AddComponentMenu(null)]
[DisallowMultipleComponent]
[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class SpeedHackProofTime : KeepAliveBehaviour<SpeedHackProofTime>
{
	private static bool inited; //Field offset: 0x0
	private static bool speedHackDetected; //Field offset: 0x1
	private static float reliableTime; //Field offset: 0x4
	private static float reliableDeltaTime; //Field offset: 0x8
	private static float reliableUnscaledTime; //Field offset: 0xC
	private static float reliableUnscaledDeltaTime; //Field offset: 0x10
	private static float reliableRealtimeSinceStartup; //Field offset: 0x14
	private static float reliableTimeSinceLevelLoad; //Field offset: 0x18
	private static bool warningShot; //Field offset: 0x1C
	private long currentReliableTicks; //Field offset: 0x28
	private long lastFrameReliableTicks; //Field offset: 0x30
	private long reliableTicksDelta; //Field offset: 0x38

	public static float deltaTime
	{
		 get { } //Length: 116
	}

	public static float realtimeSinceStartup
	{
		 get { } //Length: 116
	}

	public static float time
	{
		 get { } //Length: 116
	}

	public static float timeSinceLevelLoad
	{
		 get { } //Length: 116
	}

	public static float unscaledDeltaTime
	{
		 get { } //Length: 116
	}

	public static float unscaledTime
	{
		 get { } //Length: 116
	}

	public SpeedHackProofTime() { }

	public static void Dispose() { }

	public static float get_deltaTime() { }

	public static float get_realtimeSinceStartup() { }

	public static float get_time() { }

	public static float get_timeSinceLevelLoad() { }

	public static float get_unscaledDeltaTime() { }

	public static float get_unscaledTime() { }

	protected virtual string GetComponentName() { }

	public static void Init() { }

	private bool InitInternal() { }

	protected virtual void OnSceneLoaded(Scene scene, LoadSceneMode mode) { }

	private void OnSpeedHackDetected() { }

	private void Update() { }

	private void UpdateReliableTimeValues() { }

	private void UpdateTimeValuesFromUnityTime() { }

}

