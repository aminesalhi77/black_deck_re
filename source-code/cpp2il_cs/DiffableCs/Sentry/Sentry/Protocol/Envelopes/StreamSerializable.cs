namespace Sentry.Protocol.Envelopes;

[Nullable(0)]
[NullableContext(1)]
internal sealed class StreamSerializable : ISerializable, IDisposable
{
	[CompilerGenerated]
	private readonly Stream <Source>k__BackingField; //Field offset: 0x10

	public Stream Source
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public StreamSerializable(Stream source) { }

	public override void Dispose() { }

	[CompilerGenerated]
	public Stream get_Source() { }

	public override void Serialize(Stream stream, IDiagnosticLogger logger) { }

	public override Task SerializeAsync(Stream stream, IDiagnosticLogger logger, CancellationToken cancellationToken = null) { }

}

