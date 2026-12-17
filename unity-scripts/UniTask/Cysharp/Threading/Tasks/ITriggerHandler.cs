namespace Cysharp.Threading.Tasks;

public interface ITriggerHandler<T> where T : notnull
{
	ITriggerHandler<T> Prev { get; set; }

	ITriggerHandler<T> Next { get; set; }

	void OnNext(T value);

	void OnCompleted();
}
