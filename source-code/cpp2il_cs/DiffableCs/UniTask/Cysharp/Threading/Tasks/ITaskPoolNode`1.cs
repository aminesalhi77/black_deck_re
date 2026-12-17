namespace Cysharp.Threading.Tasks;

[NullableContext(1)]
public interface ITaskPoolNode
{

	public T NextNode
	{
		 get { } //Length: 0
	}

	public T get_NextNode() { }

}

