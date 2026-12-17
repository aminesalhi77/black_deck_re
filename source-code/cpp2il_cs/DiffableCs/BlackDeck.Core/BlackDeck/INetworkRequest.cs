namespace BlackDeck;

[NullableContext(1)]
public interface INetworkRequest
{

	public string AnalyticsName
	{
		 get { } //Length: 0
	}

	[Nullable(2)]
	public IError Error
	{
		[NullableContext(2)]
		 get { } //Length: 0
		[NullableContext(2)]
		 set { } //Length: 0
	}

	public bool IsCheck
	{
		 get { } //Length: 0
	}

	public bool IsOk
	{
		 get { } //Length: 0
	}

	public INetworkResult Result
	{
		 get { } //Length: 0
	}

	public string get_AnalyticsName() { }

	[NullableContext(2)]
	public IError get_Error() { }

	public bool get_IsCheck() { }

	public bool get_IsOk() { }

	public INetworkResult get_Result() { }

	public UniTask Send(CancellationToken token) { }

	[NullableContext(2)]
	public void set_Error(IError value) { }

	public NetworkEventType WhatToDoWithError() { }

}

