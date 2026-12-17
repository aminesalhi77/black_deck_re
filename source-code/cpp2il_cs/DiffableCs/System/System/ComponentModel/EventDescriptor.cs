namespace System.ComponentModel;

public abstract class EventDescriptor : MemberDescriptor
{

	public abstract Type ComponentType
	{
		 get { } //Length: 0
	}

	public abstract Type EventType
	{
		 get { } //Length: 0
	}

	public abstract bool IsMulticast
	{
		 get { } //Length: 0
	}

	protected EventDescriptor(string name, Attribute[] attrs) { }

	protected EventDescriptor(MemberDescriptor descr) { }

	protected EventDescriptor(MemberDescriptor descr, Attribute[] attrs) { }

	public abstract void AddEventHandler(object component, Delegate value) { }

	public abstract Type get_ComponentType() { }

	public abstract Type get_EventType() { }

	public abstract bool get_IsMulticast() { }

	public abstract void RemoveEventHandler(object component, Delegate value) { }

}

