namespace System.ComponentModel;

public interface ITypeDescriptorContext : IServiceProvider
{

	public IContainer Container
	{
		 get { } //Length: 0
	}

	public object Instance
	{
		 get { } //Length: 0
	}

	public PropertyDescriptor PropertyDescriptor
	{
		 get { } //Length: 0
	}

	public IContainer get_Container() { }

	public object get_Instance() { }

	public PropertyDescriptor get_PropertyDescriptor() { }

	public void OnComponentChanged() { }

	public bool OnComponentChanging() { }

}

