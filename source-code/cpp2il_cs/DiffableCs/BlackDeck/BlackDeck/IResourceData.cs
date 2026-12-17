namespace BlackDeck;

[NullableContext(1)]
public interface IResourceData
{

	public object Object
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public int RefCount
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public object get_Object() { }

	public int get_RefCount() { }

	public void set_Object(object value) { }

	public void set_RefCount(int value) { }

}

