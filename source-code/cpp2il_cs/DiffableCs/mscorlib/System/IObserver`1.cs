namespace System;

public interface IObserver
{

	public void OnCompleted() { }

	public void OnNext(T value) { }

}

