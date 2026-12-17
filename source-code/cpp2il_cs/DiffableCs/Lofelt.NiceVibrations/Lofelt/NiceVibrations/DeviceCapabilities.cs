namespace Lofelt.NiceVibrations;

public static class DeviceCapabilities
{
	[CompilerGenerated]
	private static readonly RuntimePlatform <platform>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly int <platformVersion>k__BackingField; //Field offset: 0x4
	private static bool _meetsAdvancedRequirements; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly bool <isVersionSupported>k__BackingField; //Field offset: 0x9
	private static bool _hasAmplitudeControl; //Field offset: 0xA
	private static bool _hasFrequencyControl; //Field offset: 0xB
	private static bool _hasAmplitudeModulation; //Field offset: 0xC
	private static bool _hasFrequencyModulation; //Field offset: 0xD
	private static bool _hasEmphasis; //Field offset: 0xE
	private static bool _canEmulateEmphasis; //Field offset: 0xF
	private static bool _canLoop; //Field offset: 0x10

	public static bool canEmulateEmphasis
	{
		 get { } //Length: 88
	}

	public static bool canLoop
	{
		 get { } //Length: 88
	}

	public static bool hasAmplitudeControl
	{
		 get { } //Length: 88
	}

	public static bool hasAmplitudeModulation
	{
		 get { } //Length: 88
	}

	public static bool hasEmphasis
	{
		 get { } //Length: 88
	}

	public static bool hasFrequencyControl
	{
		 get { } //Length: 88
	}

	public static bool hasFrequencyModulation
	{
		 get { } //Length: 88
	}

	public static bool isVersionSupported
	{
		[CompilerGenerated]
		 get { } //Length: 88
	}

	public static bool meetsAdvancedRequirements
	{
		 get { } //Length: 88
	}

	public static RuntimePlatform platform
	{
		[CompilerGenerated]
		 get { } //Length: 88
	}

	public static int platformVersion
	{
		[CompilerGenerated]
		 get { } //Length: 88
	}

	private static DeviceCapabilities() { }

	public static bool get_canEmulateEmphasis() { }

	public static bool get_canLoop() { }

	public static bool get_hasAmplitudeControl() { }

	public static bool get_hasAmplitudeModulation() { }

	public static bool get_hasEmphasis() { }

	public static bool get_hasFrequencyControl() { }

	public static bool get_hasFrequencyModulation() { }

	[CompilerGenerated]
	public static bool get_isVersionSupported() { }

	public static bool get_meetsAdvancedRequirements() { }

	[CompilerGenerated]
	public static RuntimePlatform get_platform() { }

	[CompilerGenerated]
	public static int get_platformVersion() { }

	public static void Init() { }

}

