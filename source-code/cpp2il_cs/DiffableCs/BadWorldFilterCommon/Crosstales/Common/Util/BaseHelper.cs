namespace Crosstales.Common.Util;

[Nullable(0)]
[NullableContext(1)]
public abstract class BaseHelper
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<Assembly, IEnumerable`1<Type>> <>9__66_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		[NullableContext(0)]
		internal IEnumerable<Type> <InvokeMethod>b__66_0(Assembly assembly) { }

	}

	public static bool ApplicationIsPlaying; //Field offset: 0x0
	protected static readonly Random rnd; //Field offset: 0x8
	private static String[] args; //Field offset: 0x10
	private static int androidAPILevel; //Field offset: 0x18

	public static int AndroidAPILevel
	{
		 get { } //Length: 252
	}

	public static CultureInfo BaseCulture
	{
		 get { } //Length: 344
	}

	public static Platform CurrentPlatform
	{
		 get { } //Length: 128
	}

	public static bool isAndroidPlatform
	{
		 get { } //Length: 8
	}

	public static bool isAppleBasedPlatform
	{
		 get { } //Length: 112
	}

	public static bool isEditor
	{
		 get { } //Length: 112
	}

	public static bool isEditorMode
	{
		 get { } //Length: 84
	}

	public static bool isIL2CPP
	{
		 get { } //Length: 8
	}

	public static bool isIOSBasedPlatform
	{
		 get { } //Length: 96
	}

	public static bool isIOSPlatform
	{
		 get { } //Length: 8
	}

	public static bool isLinuxEditor
	{
		 get { } //Length: 8
	}

	public static bool isLinuxPlatform
	{
		 get { } //Length: 8
	}

	public static bool isMacOSEditor
	{
		 get { } //Length: 8
	}

	public static bool isMacOSPlatform
	{
		 get { } //Length: 8
	}

	public static bool isMobilePlatform
	{
		 get { } //Length: 80
	}

	public static bool isPS4Platform
	{
		 get { } //Length: 8
	}

	public static bool isStandalonePlatform
	{
		 get { } //Length: 112
	}

	public static bool isTvOSPlatform
	{
		 get { } //Length: 8
	}

	public static bool isWebGLPlatform
	{
		 get { } //Length: 8
	}

	public static bool isWebPlatform
	{
		 get { } //Length: 80
	}

	public static bool isWindowsBasedPlatform
	{
		 get { } //Length: 112
	}

	public static bool isWindowsEditor
	{
		 get { } //Length: 8
	}

	public static bool isWindowsPlatform
	{
		 get { } //Length: 8
	}

	public static bool isWSABasedPlatform
	{
		 get { } //Length: 96
	}

	public static bool isWSAPlatform
	{
		 get { } //Length: 8
	}

	public static bool isXboxOnePlatform
	{
		 get { } //Length: 8
	}

	private static BaseHelper() { }

	protected BaseHelper() { }

	private static string addLeadingZero(int value) { }

	public static string CreateString(string replaceChars, int stringLength) { }

	public static string FormatBytesToHRF(long bytes, bool useSI = false) { }

	public static string FormatSecondsToHRF(double seconds) { }

	public static string GenerateLoremIpsum(int length, int minSentences = 1, int maxSentences = 2147483647, int minWords = 1, int maxWords = 15) { }

	public static int get_AndroidAPILevel() { }

	public static CultureInfo get_BaseCulture() { }

	public static Platform get_CurrentPlatform() { }

	public static bool get_isAndroidPlatform() { }

	public static bool get_isAppleBasedPlatform() { }

	public static bool get_isEditor() { }

	public static bool get_isEditorMode() { }

	public static bool get_isIL2CPP() { }

	public static bool get_isIOSBasedPlatform() { }

	public static bool get_isIOSPlatform() { }

	public static bool get_isLinuxEditor() { }

	public static bool get_isLinuxPlatform() { }

	public static bool get_isMacOSEditor() { }

	public static bool get_isMacOSPlatform() { }

	public static bool get_isMobilePlatform() { }

	public static bool get_isPS4Platform() { }

	public static bool get_isStandalonePlatform() { }

	public static bool get_isTvOSPlatform() { }

	public static bool get_isWebGLPlatform() { }

	public static bool get_isWebPlatform() { }

	public static bool get_isWindowsBasedPlatform() { }

	public static bool get_isWindowsEditor() { }

	public static bool get_isWindowsPlatform() { }

	public static bool get_isWSABasedPlatform() { }

	public static bool get_isWSAPlatform() { }

	public static bool get_isXboxOnePlatform() { }

	public static string GetArgument(string name) { }

	public static String[] GetArguments() { }

	public static Color HSVToRGB(float h, float s, float v, float a = 1) { }

	[RuntimeInitializeOnLoadMethod]
	private static void initialize() { }

	public static object InvokeMethod(string className, string methodName, Object[] parameters) { }

	public static SystemLanguage ISO639ToLanguage(string isoCode) { }

	public static string LanguageToISO639(SystemLanguage language) { }

	public static List<String> SplitStringToLines(string text, bool ignoreCommentedLines = true, int skipHeaderLines = 0, int skipFooterLines = 0) { }

}

