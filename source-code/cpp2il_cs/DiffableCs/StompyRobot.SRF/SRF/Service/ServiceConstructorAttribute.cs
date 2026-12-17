namespace SRF.Service;

[AttributeUsage(AttributeTargets::Method (64))]
[Nullable(0)]
[NullableContext(1)]
public sealed class ServiceConstructorAttribute : PreserveAttribute
{
	[CompilerGenerated]
	private Type <ServiceType>k__BackingField; //Field offset: 0x10

	public private Type ServiceType
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public ServiceConstructorAttribute(Type serviceType) { }

	[CompilerGenerated]
	public Type get_ServiceType() { }

	[CompilerGenerated]
	private void set_ServiceType(Type value) { }

}

