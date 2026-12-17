namespace System.ComponentModel;

public interface ISite : IServiceProvider
{

	public IComponent Component
	{
		 get { } //Length: 0
	}

	public IContainer Container
	{
		 get { } //Length: 0
	}

	public bool DesignMode
	{
		 get { } //Length: 0
	}

	public string Name
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public IComponent get_Component() { }

	public IContainer get_Container() { }

	public bool get_DesignMode() { }

	public string get_Name() { }

	public void set_Name(string value) { }

}

