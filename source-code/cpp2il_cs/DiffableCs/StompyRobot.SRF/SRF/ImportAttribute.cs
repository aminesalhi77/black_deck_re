namespace SRF;

[AttributeUsage(AttributeTargets::Field (256))]
[Nullable(0)]
[NullableContext(1)]
public class ImportAttribute : Attribute
{
	public readonly Type Service; //Field offset: 0x10

	public ImportAttribute() { }

	public ImportAttribute(Type serviceType) { }

}

