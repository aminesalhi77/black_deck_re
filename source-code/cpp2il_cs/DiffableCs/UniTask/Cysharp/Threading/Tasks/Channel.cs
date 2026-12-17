namespace Cysharp.Threading.Tasks;

public static class Channel
{

	[NullableContext(1)]
	public static Channel<T> CreateSingleConsumerUnbounded() { }

}

