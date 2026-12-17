namespace Sentry.PlatformAbstractions;

[Nullable(0)]
[NullableContext(2)]
public class SentryRuntime : IEquatable<SentryRuntime>
{
	[Nullable(1)]
	private static Lazy<SentryRuntime> _currentRuntime; //Field offset: 0x0
	[CompilerGenerated]
	private readonly string <Name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Version>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <Raw>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly string <Identifier>k__BackingField; //Field offset: 0x28

	[Nullable(1)]
	public static SentryRuntime Current
	{
		[NullableContext(1)]
		 get { } //Length: 120
	}

	public string Identifier
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string Raw
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public string Version
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private static SentryRuntime() { }

	public SentryRuntime(string name = null, string version = null, string raw = null, string identifier = null) { }

	public override bool Equals(SentryRuntime other) { }

	public virtual bool Equals(object obj) { }

	[NullableContext(1)]
	public static SentryRuntime get_Current() { }

	[CompilerGenerated]
	public string get_Identifier() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public string get_Raw() { }

	[CompilerGenerated]
	public string get_Version() { }

	public virtual int GetHashCode() { }

	public virtual string ToString() { }

}

