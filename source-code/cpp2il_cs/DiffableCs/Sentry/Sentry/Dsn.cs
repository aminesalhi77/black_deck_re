namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
internal sealed class Dsn
{
	[CompilerGenerated]
	private readonly string <Source>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <ProjectId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[Nullable(2)]
	private readonly string <Path>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[Nullable(2)]
	private readonly string <SecretKey>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly string <PublicKey>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Uri <ApiBaseUri>k__BackingField; //Field offset: 0x38

	private Uri ApiBaseUri
	{
		[CompilerGenerated]
		private get { } //Length: 8
	}

	public string PublicKey
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Nullable(2)]
	public string SecretKey
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
	}

	public string Source
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private Dsn(string source, string projectId, string path, string secretKey, string publicKey, Uri apiBaseUri) { }

	[CompilerGenerated]
	private Uri get_ApiBaseUri() { }

	[CompilerGenerated]
	public string get_PublicKey() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public string get_SecretKey() { }

	[CompilerGenerated]
	public string get_Source() { }

	public Uri GetEnvelopeEndpointUri() { }

	[NullableContext(2)]
	public static bool IsDisabled(string dsn) { }

	public static Dsn Parse(string dsn) { }

	public virtual string ToString() { }

}

