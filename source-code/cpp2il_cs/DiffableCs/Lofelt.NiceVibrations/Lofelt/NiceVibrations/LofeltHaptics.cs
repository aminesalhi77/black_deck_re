namespace Lofelt.NiceVibrations;

[Nullable(0)]
[NullableContext(1)]
public static class LofeltHaptics
{
	private static AndroidJavaObject lofeltHaptics; //Field offset: 0x0
	private static AndroidJavaObject hapticPatterns; //Field offset: 0x8
	private static long nativeController; //Field offset: 0x10
	private static IntPtr playMethodId; //Field offset: 0x18
	private static IntPtr stopMethodId; //Field offset: 0x20
	private static IntPtr seekMethodId; //Field offset: 0x28
	private static IntPtr loopMethodId; //Field offset: 0x30
	private static IntPtr setAmplitudeMultiplicationMethodId; //Field offset: 0x38
	private static IntPtr playMaximumAmplitudePattern; //Field offset: 0x40

	private static LofeltHaptics() { }

	public static bool DeviceMeetsMinimumPlatformRequirements() { }

	public static float GetClipDuration() { }

	public static void Initialize() { }

	public static void Load(Byte[] data) { }

	private static bool lofeltHapticsLoadDirect(IntPtr controller, in Byte[] bytes, long size) { }

	public static void Loop(bool enabled) { }

	public static void Play() { }

	public static void PlayMaximumAmplitudePattern(Single[] timings) { }

	public static void Release() { }

	public static void Seek(float time) { }

	public static void SetAmplitudeMultiplication(float factor) { }

	public static void SetFrequencyShift(float shift) { }

	public static void Stop() { }

	public static void StopPattern() { }

	public static void TriggerPresetHaptics(int type) { }

}

