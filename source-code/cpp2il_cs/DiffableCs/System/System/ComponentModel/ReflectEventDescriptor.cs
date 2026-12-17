namespace System.ComponentModel;

internal sealed class ReflectEventDescriptor : EventDescriptor
{
	private Type _type; //Field offset: 0x60
	private readonly Type _componentClass; //Field offset: 0x68
	private MethodInfo _addMethod; //Field offset: 0x70
	private MethodInfo _removeMethod; //Field offset: 0x78
	private EventInfo _realEvent; //Field offset: 0x80
	private bool _filledMethods; //Field offset: 0x88

	public virtual Type ComponentType
	{
		 get { } //Length: 8
	}

	public virtual Type EventType
	{
		 get { } //Length: 24
	}

	public virtual bool IsMulticast
	{
		 get { } //Length: 176
	}

	public ReflectEventDescriptor(Type componentClass, string name, Type type, Attribute[] attributes) { }

	public ReflectEventDescriptor(Type componentClass, EventInfo eventInfo) { }

	public ReflectEventDescriptor(Type componentType, EventDescriptor oldReflectEventDescriptor, Attribute[] attributes) { }

	public virtual void AddEventHandler(object component, Delegate value) { }

	protected virtual void FillAttributes(IList attributes) { }

	private void FillEventInfoAttribute(EventInfo realEventInfo, IList attributes) { }

	private void FillMethods() { }

	private void FillSingleMethodAttribute(MethodInfo realMethodInfo, IList attributes) { }

	public virtual Type get_ComponentType() { }

	public virtual Type get_EventType() { }

	public virtual bool get_IsMulticast() { }

	public virtual void RemoveEventHandler(object component, Delegate value) { }

}

