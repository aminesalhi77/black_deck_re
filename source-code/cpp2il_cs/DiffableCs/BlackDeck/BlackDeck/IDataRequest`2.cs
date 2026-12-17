namespace BlackDeck;

[NullableContext(1)]
public interface IDataRequest : IDataRequest
{

	[JsonIgnore]
	public Action<TRequest> OnComplete
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	[JsonIgnore]
	public Action<TRequest> OnError
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	[JsonIgnore]
	public TResult Result
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Action<TRequest> get_OnComplete() { }

	public Action<TRequest> get_OnError() { }

	public TResult get_Result() { }

	public void set_OnComplete(Action<TRequest> value) { }

	public void set_OnError(Action<TRequest> value) { }

	public void set_Result(TResult value) { }

}

