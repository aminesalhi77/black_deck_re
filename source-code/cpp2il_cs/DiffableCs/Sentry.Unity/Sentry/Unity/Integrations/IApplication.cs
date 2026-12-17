namespace Sentry.Unity.Integrations;

[NullableContext(1)]
internal interface IApplication
{

	public event LogCallback LogMessageReceived
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action Quitting
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public string ActiveSceneName
	{
		 get { } //Length: 0
	}

	public string BuildGUID
	{
		 get { } //Length: 0
	}

	public bool IsEditor
	{
		 get { } //Length: 0
	}

	public string PersistentDataPath
	{
		 get { } //Length: 0
	}

	public RuntimePlatform Platform
	{
		 get { } //Length: 0
	}

	public string ProductName
	{
		 get { } //Length: 0
	}

	public string UnityVersion
	{
		 get { } //Length: 0
	}

	public string Version
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_LogMessageReceived(LogCallback value) { }

	[CompilerGenerated]
	public void add_Quitting(Action value) { }

	public string get_ActiveSceneName() { }

	public string get_BuildGUID() { }

	public bool get_IsEditor() { }

	public string get_PersistentDataPath() { }

	public RuntimePlatform get_Platform() { }

	public string get_ProductName() { }

	public string get_UnityVersion() { }

	public string get_Version() { }

	[CompilerGenerated]
	public void remove_LogMessageReceived(LogCallback value) { }

	[CompilerGenerated]
	public void remove_Quitting(Action value) { }

}

