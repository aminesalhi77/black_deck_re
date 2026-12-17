namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
internal sealed class SentryValues : ISentryJsonSerializable
{
	[CompilerGenerated]
	private readonly IEnumerable<T> <Values>k__BackingField; //Field offset: 0x0

	public IEnumerable<T> Values
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public SentryValues`1(IEnumerable<T> values) { }

	[CompilerGenerated]
	public IEnumerable<T> get_Values() { }

	public override void WriteTo(Utf8JsonWriter writer, IDiagnosticLogger logger) { }

}

