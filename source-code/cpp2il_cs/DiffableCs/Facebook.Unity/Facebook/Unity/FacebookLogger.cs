namespace Facebook.Unity;

internal static class FacebookLogger
{
	private class DebugLogger : IFacebookLogger
	{

		public DebugLogger() { }

		public override void Info(string msg) { }

		public override void Log(string msg) { }

		public override void Warn(string msg) { }

	}

	[CompilerGenerated]
	private static IFacebookLogger <Instance>k__BackingField; //Field offset: 0x0

	internal static IFacebookLogger Instance
	{
		[CompilerGenerated]
		private get { } //Length: 88
		[CompilerGenerated]
		internal set { } //Length: 104
	}

	private static FacebookLogger() { }

	[CompilerGenerated]
	private static IFacebookLogger get_Instance() { }

	public static void Info(string msg) { }

	public static void Log(string msg) { }

	[CompilerGenerated]
	internal static void set_Instance(IFacebookLogger value) { }

	public static void Warn(string msg) { }

	public static void Warn(string format, String[] args) { }

}

