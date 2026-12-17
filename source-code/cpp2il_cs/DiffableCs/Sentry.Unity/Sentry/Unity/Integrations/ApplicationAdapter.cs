namespace Sentry.Unity.Integrations;

[Nullable(0)]
[NullableContext(1)]
public sealed class ApplicationAdapter : IApplication
{
	public static readonly ApplicationAdapter Instance; //Field offset: 0x0
	[CompilerGenerated]
	[Nullable(2)]
	private LogCallback LogMessageReceived; //Field offset: 0x10
	[CompilerGenerated]
	[Nullable(2)]
	private Action Quitting; //Field offset: 0x18

	[Nullable(2)]
	public override event LogCallback LogMessageReceived
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 add { } //Length: 156
		[CompilerGenerated]
		[NullableContext(2)]
		 remove { } //Length: 156
	}

	[Nullable(2)]
	public override event Action Quitting
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 add { } //Length: 156
		[CompilerGenerated]
		[NullableContext(2)]
		 remove { } //Length: 156
	}

	public override string ActiveSceneName
	{
		 get { } //Length: 100
	}

	public override string BuildGUID
	{
		 get { } //Length: 80
	}

	public override bool IsEditor
	{
		 get { } //Length: 80
	}

	public override string PersistentDataPath
	{
		 get { } //Length: 80
	}

	public override RuntimePlatform Platform
	{
		 get { } //Length: 80
	}

	public override string ProductName
	{
		 get { } //Length: 80
	}

	public override string UnityVersion
	{
		 get { } //Length: 80
	}

	public override string Version
	{
		 get { } //Length: 80
	}

	private static ApplicationAdapter() { }

	private ApplicationAdapter() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override void add_LogMessageReceived(LogCallback value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override void add_Quitting(Action value) { }

	public override string get_ActiveSceneName() { }

	public override string get_BuildGUID() { }

	public override bool get_IsEditor() { }

	public override string get_PersistentDataPath() { }

	public override RuntimePlatform get_Platform() { }

	public override string get_ProductName() { }

	public override string get_UnityVersion() { }

	public override string get_Version() { }

	private void OnLogMessageReceived(string condition, string stackTrace, LogType type) { }

	private void OnQuitting() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override void remove_LogMessageReceived(LogCallback value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override void remove_Quitting(Action value) { }

}

