namespace System.ComponentModel;

public interface INestedContainer : IContainer, IDisposable
{

	public IComponent Owner
	{
		 get { } //Length: 0
	}

	public IComponent get_Owner() { }

}

