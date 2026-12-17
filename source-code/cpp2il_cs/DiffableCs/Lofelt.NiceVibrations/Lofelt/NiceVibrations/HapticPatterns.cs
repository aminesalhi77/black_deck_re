namespace Lofelt.NiceVibrations;

[Nullable(0)]
[NullableContext(1)]
public static class HapticPatterns
{
	[Nullable(0)]
	private struct Pattern
	{
		private static string clipJsonTemplate; //Field offset: 0x0
		public Single[] time; //Field offset: 0x0
		public Single[] amplitude; //Field offset: 0x8

		private static Pattern() { }

		public Pattern(Single[] time, Single[] amplitude) { }

		public string ToClip() { }

		public GamepadRumble ToRumble() { }

	}

	[Nullable(0)]
	public struct Preset
	{
		public PresetType type; //Field offset: 0x0
		public Single[] maximumAmplitudePattern; //Field offset: 0x8
		public Byte[] jsonClip; //Field offset: 0x10

		public Preset(PresetType type, Single[] time, Single[] amplitude) { }

		public float GetDuration() { }

	}

	[NullableContext(0)]
	internal enum PresetType
	{
		Selection = 0,
		Success = 1,
		Warning = 2,
		Failure = 3,
		LightImpact = 4,
		MediumImpact = 5,
		HeavyImpact = 6,
		RigidImpact = 7,
		SoftImpact = 8,
		None = -1,
	}

	private static string emphasisTemplate; //Field offset: 0x0
	private static string constantTemplate; //Field offset: 0x8
	private static NumberFormatInfo numberFormat; //Field offset: 0x10
	private static Single[] constantPatternTime; //Field offset: 0x18
	internal static Preset Selection; //Field offset: 0x20
	internal static Preset Light; //Field offset: 0x38
	internal static Preset Medium; //Field offset: 0x50
	internal static Preset Heavy; //Field offset: 0x68
	internal static Preset Rigid; //Field offset: 0x80
	internal static Preset Soft; //Field offset: 0x98
	internal static Preset Success; //Field offset: 0xB0
	internal static Preset Failure; //Field offset: 0xC8
	internal static Preset Warning; //Field offset: 0xE0

	private static HapticPatterns() { }

	public static float GetPresetDuration(PresetType presetType) { }

	private static Preset GetPresetForType(PresetType type) { }

	public static void PlayConstant(float amplitude, float frequency, float duration) { }

	public static void PlayEmphasis(float amplitude, float frequency) { }

	public static void PlayPreset(PresetType presetType) { }

	private static PresetType presetTypeForEmphasis(float amplitude) { }

}

