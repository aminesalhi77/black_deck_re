namespace Google.Protobuf.Reflection;

internal abstract class FieldAccessorBase : IFieldAccessor
{
	private readonly Func<IMessage, Object> getValueDelegate; //Field offset: 0x10
	[CompilerGenerated]
	private readonly FieldDescriptor <Descriptor>k__BackingField; //Field offset: 0x18

	public override FieldDescriptor Descriptor
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	internal FieldAccessorBase(PropertyInfo property, FieldDescriptor descriptor) { }

	public abstract void Clear(IMessage message) { }

	[CompilerGenerated]
	public override FieldDescriptor get_Descriptor() { }

	public override object GetValue(IMessage message) { }

	public abstract bool HasValue(IMessage message) { }

	public abstract void SetValue(IMessage message, object value) { }

}

