namespace System;

public interface IObserver<in T>
{
	void OnNext(T value);

	void OnCompleted();
}
