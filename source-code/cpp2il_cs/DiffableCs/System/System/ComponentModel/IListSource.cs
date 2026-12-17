namespace System.ComponentModel;

[MergableProperty(False)]
public interface IListSource
{

	public bool ContainsListCollection
	{
		 get { } //Length: 0
	}

	public bool get_ContainsListCollection() { }

	public IList GetList() { }

}

