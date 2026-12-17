namespace Sentry.Unity;

[Nullable(0)]
[NullableContext(2)]
public sealed class SentryCliOptions : ScriptableObject
{
	[Nullable(1)]
	internal const string ConfigName = "SentryCliOptions"; //Field offset: 0x0
	[Nullable(1)]
	public const string EditorMenuPath = "Tools -> Sentry -> Debug Symbols"; //Field offset: 0x0
	[CompilerGenerated]
	[SerializeField]
	private bool <UploadSymbols>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private bool <UploadDevelopmentSymbols>k__BackingField; //Field offset: 0x19
	[CompilerGenerated]
	[SerializeField]
	private bool <UploadSources>k__BackingField; //Field offset: 0x1A
	[CompilerGenerated]
	[SerializeField]
	private string <UrlOverride>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private string <Auth>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private string <Organization>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private string <Project>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private bool <IgnoreCliErrors>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private SentryCliOptionsConfiguration <CliOptionsConfiguration>k__BackingField; //Field offset: 0x48

	public string Auth
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public SentryCliOptionsConfiguration CliOptionsConfiguration
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool IgnoreCliErrors
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public string Organization
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string Project
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public bool UploadDevelopmentSymbols
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public bool UploadSources
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public bool UploadSymbols
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 12
	}

	public string UrlOverride
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public SentryCliOptions() { }

	[CompilerGenerated]
	public string get_Auth() { }

	[CompilerGenerated]
	public SentryCliOptionsConfiguration get_CliOptionsConfiguration() { }

	[CompilerGenerated]
	public bool get_IgnoreCliErrors() { }

	[CompilerGenerated]
	public string get_Organization() { }

	[CompilerGenerated]
	public string get_Project() { }

	[CompilerGenerated]
	public bool get_UploadDevelopmentSymbols() { }

	[CompilerGenerated]
	public bool get_UploadSources() { }

	[CompilerGenerated]
	public bool get_UploadSymbols() { }

	[CompilerGenerated]
	public string get_UrlOverride() { }

	[NullableContext(1)]
	internal static string GetConfigPath(string notDefaultConfigName = null) { }

	public bool IsValid(IDiagnosticLogger logger, bool isDevelopmentBuild) { }

	[NullableContext(1)]
	private static void MissingFieldWarning(IDiagnosticLogger logger, string name) { }

	[CompilerGenerated]
	public void set_Auth(string value) { }

	[CompilerGenerated]
	public void set_CliOptionsConfiguration(SentryCliOptionsConfiguration value) { }

	[CompilerGenerated]
	public void set_IgnoreCliErrors(bool value) { }

	[CompilerGenerated]
	public void set_Organization(string value) { }

	[CompilerGenerated]
	public void set_Project(string value) { }

	[CompilerGenerated]
	public void set_UploadDevelopmentSymbols(bool value) { }

	[CompilerGenerated]
	public void set_UploadSources(bool value) { }

	[CompilerGenerated]
	public void set_UploadSymbols(bool value) { }

	[CompilerGenerated]
	public void set_UrlOverride(string value) { }

}

