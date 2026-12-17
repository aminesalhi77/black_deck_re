namespace Lofelt.NiceVibrations;

[Nullable(0)]
[NullableContext(1)]
public static class HapticController
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static SendOrPostCallback <>9__29_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal void <Init>b__29_1(object _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass29_0
	{
		[Nullable(0)]
		public SynchronizationContext syncContext; //Field offset: 0x10

		public <>c__DisplayClass29_0() { }

		internal void <Init>b__0(object obj, ElapsedEventArgs args) { }

	}

	private static bool lofeltHapticsInitalized; //Field offset: 0x0
	private static Timer playbackFinishedTimer; //Field offset: 0x8
	private static float clipLoadedDurationSecs; //Field offset: 0x10
	private static bool clipLoaded; //Field offset: 0x14
	private static float lastSeekTime; //Field offset: 0x18
	private static bool deviceMeetsAdvancedRequirements; //Field offset: 0x1C
	private static bool isLoopingEnabledByUser; //Field offset: 0x1D
	private static bool isPlaybackLooping; //Field offset: 0x1E
	private static PresetType _fallbackPreset; //Field offset: 0x20
	internal static bool _hapticsEnabled; //Field offset: 0x24
	internal static float _outputLevel; //Field offset: 0x28
	internal static float _clipLevel; //Field offset: 0x2C
	public static Action LoadedClipChanged; //Field offset: 0x30
	public static Action PlaybackStarted; //Field offset: 0x38
	public static Action PlaybackStopped; //Field offset: 0x40

	[DefaultValue(0)]
	public static float clipFrequencyShift
	{
		 set { } //Length: 128
	}

	[DefaultValue(1)]
	public static float clipLevel
	{
		 get { } //Length: 88
		 set { } //Length: 100
	}

	public static PresetType fallbackPreset
	{
		 get { } //Length: 88
		 set { } //Length: 92
	}

	public static bool hapticsEnabled
	{
		 get { } //Length: 88
		 set { } //Length: 144
	}

	[DefaultValue(1)]
	public static float outputLevel
	{
		 get { } //Length: 88
		 set { } //Length: 100
	}

	private static HapticController() { }

	private static void ApplyLevelsToGamepadRumbler() { }

	private static void ApplyLevelsToLofeltHaptics() { }

	public static float get_clipLevel() { }

	public static PresetType get_fallbackPreset() { }

	public static bool get_hapticsEnabled() { }

	public static float get_outputLevel() { }

	private static void HandleFinishedPlayback() { }

	public static bool Init() { }

	public static bool IsPlaying() { }

	public static void Load(Byte[] json, GamepadRumble rumble) { }

	public static void Load(HapticClip clip) { }

	public static void Load(Byte[] data) { }

	public static void Loop(bool enabled) { }

	public static void Play() { }

	public static void Play(HapticClip clip) { }

	public static void ProcessApplicationFocus(bool hasFocus) { }

	public static void Reset() { }

	public static void Seek(float time) { }

	public static void set_clipFrequencyShift(float value) { }

	public static void set_clipLevel(float value) { }

	public static void set_fallbackPreset(PresetType value) { }

	public static void set_hapticsEnabled(bool value) { }

	public static void set_outputLevel(float value) { }

	public static void Stop() { }

}

