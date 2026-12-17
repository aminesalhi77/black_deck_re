namespace Cysharp.Threading.Tasks;

[Nullable(0)]
[NullableContext(1)]
public struct TaskPool
{
	private int gate; //Field offset: 0x0
	private int size; //Field offset: 0x0
	private T root; //Field offset: 0x0

	public int Size
	{
		 get { } //Length: 8
	}

	public int get_Size() { }

	public bool TryPop(out T result) { }

	public bool TryPush(T item) { }

}

