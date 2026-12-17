namespace Crosstales.Common.Util;

public class SingletonHelper
{
	[CompilerGenerated]
	private static bool <isQuitting>k__BackingField; //Field offset: 0x0
	private static bool isInitialized; //Field offset: 0x1

	public static bool isQuitting
	{
		[CompilerGenerated]
		 get { } //Length: 88
		[CompilerGenerated]
		 set { } //Length: 96
	}

	private static SingletonHelper() { }

	public SingletonHelper() { }

	[CompilerGenerated]
	public static bool get_isQuitting() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSceneLoad (1))]
	private static void initialize() { }

	private static void onQuitting() { }

	private static void onSceneLoaded(Scene scene, LoadSceneMode mode) { }

	[CompilerGenerated]
	public static void set_isQuitting(bool value) { }

}

