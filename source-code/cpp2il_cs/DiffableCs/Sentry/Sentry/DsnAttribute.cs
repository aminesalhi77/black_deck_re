namespace Sentry;

[AttributeUsage(AttributeTargets::Assembly (1))]
[Nullable(0)]
[NullableContext(1)]
public class DsnAttribute : Attribute
{
	[CompilerGenerated]
	private readonly string <Dsn>k__BackingField; //Field offset: 0x10

	public string Dsn
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[CompilerGenerated]
	public string get_Dsn() { }

}

