using System.Globalization;

namespace Lofelt.NiceVibrations;

public static class HapticPatterns
{
	public enum PresetType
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
		None = -1
	}

	private struct Pattern
	{
		public float[] time = null;

		public float[] amplitude = null;

		private static string clipJsonTemplate;

		static Pattern()
		{
		}

		public Pattern(float[] time, float[] amplitude)
		{
		}

		public GamepadRumble ToRumble()
		{
			return default;
		}

		public string ToClip()
		{
			return null;
		}
	}

	internal struct Preset(PresetType type, float[] time, float[] amplitude)
	{
		public PresetType type = PresetType.Selection;

		public float[] maximumAmplitudePattern = null;

		public byte[] jsonClip = null;

		public float GetDuration()
		{
			return 0f;
		}
	}

	private static string emphasisTemplate;

	private static string constantTemplate;

	private static NumberFormatInfo numberFormat;

	private static float[] constantPatternTime;

	internal static Preset Selection;

	internal static Preset Light;

	internal static Preset Medium;

	internal static Preset Heavy;

	internal static Preset Rigid;

	internal static Preset Soft;

	internal static Preset Success;

	internal static Preset Failure;

	internal static Preset Warning;

	static HapticPatterns()
	{
	}

	public static void PlayEmphasis(float amplitude, float frequency)
	{
	}

	private static PresetType presetTypeForEmphasis(float amplitude)
	{
		return PresetType.Selection;
	}

	public static void PlayConstant(float amplitude, float frequency, float duration)
	{
	}

	private static Preset GetPresetForType(PresetType type)
	{
		return default;
	}

	public static void PlayPreset(PresetType presetType)
	{
	}

	public static float GetPresetDuration(PresetType presetType)
	{
		return 0f;
	}
}
