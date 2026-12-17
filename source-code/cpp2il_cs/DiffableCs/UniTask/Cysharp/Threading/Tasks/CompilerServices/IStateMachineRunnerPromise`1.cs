namespace Cysharp.Threading.Tasks.CompilerServices;

[NullableContext(1)]
internal interface IStateMachineRunnerPromise : IUniTaskSource<T>, IUniTaskSource, IValueTaskSource, IValueTaskSource<T>
{

	public Action MoveNext
	{
		 get { } //Length: 0
	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	public UniTask<T> Task
	{
		 get { } //Length: 0
	}

	public Action get_MoveNext() { }

	public UniTask<T> get_Task() { }

	public void SetException(Exception exception) { }

	public void SetResult(T result) { }

}

