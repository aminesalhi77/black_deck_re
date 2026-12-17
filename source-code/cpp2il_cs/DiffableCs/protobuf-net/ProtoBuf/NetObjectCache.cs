namespace ProtoBuf;

internal sealed class NetObjectCache
{
	private MutableList underlyingList; //Field offset: 0x10
	private object rootObject; //Field offset: 0x18
	private int trapStartIndex; //Field offset: 0x20
	private Dictionary<String, Int32> stringKeys; //Field offset: 0x28
	private Dictionary<Object, Int32> objectKeys; //Field offset: 0x30

	private MutableList List
	{
		private get { } //Length: 108
	}

	public NetObjectCache() { }

	internal void Clear() { }

	private MutableList get_List() { }

	internal void RegisterTrappedObject(object value) { }

	internal void SetKeyedObject(int key, object value) { }

}

