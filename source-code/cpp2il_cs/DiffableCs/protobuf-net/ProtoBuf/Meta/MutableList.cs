namespace ProtoBuf.Meta;

[DefaultMember("Item")]
internal sealed class MutableList : BasicList
{

	public object Item
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	public MutableList() { }

	public void Clear() { }

	public object get_Item(int index) { }

	public void RemoveLast() { }

	public void set_Item(int index, object value) { }

}

