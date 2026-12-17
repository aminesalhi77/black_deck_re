namespace System.ComponentModel;

public interface IContainer : IDisposable
{

	public ComponentCollection Components
	{
		 get { } //Length: 0
	}

	public void Add(IComponent component) { }

	public void Add(IComponent component, string name) { }

	public ComponentCollection get_Components() { }

	public void Remove(IComponent component) { }

}

