namespace BlackDeck.Network;

[Nullable(0)]
[NullableContext(1)]
public abstract class NetworkRequestBase2 : INetworkRequest
{
	protected const int AttemptDelay = 500; //Field offset: 0x0
	protected const int DelayCap = 20000; //Field offset: 0x0
	[CompilerGenerated]
	private int <Attempts>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private TResult <Result>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[Nullable(2)]
	private IError <Error>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private Func<NetworkEventType> <ErrorReactionStrategy>k__BackingField; //Field offset: 0x0

	public abstract string AnalyticsName
	{
		 get { } //Length: 0
	}

	public int Attempts
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	private override INetworkResult BlackDeck.INetworkRequest.Result
	{
		private get { } //Length: 8
	}

	[Nullable(2)]
	public override IError Error
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(2)]
		 set { } //Length: 8
	}

	public Func<NetworkEventType> ErrorReactionStrategy
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public override bool IsCheck
	{
		 get { } //Length: 8
	}

	public override bool IsOk
	{
		 get { } //Length: 180
	}

	public TResult Result
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	protected NetworkRequestBase2`1() { }

	[CompilerGenerated]
	private NetworkEventType <.ctor>b__27_0() { }

	public static NetworkEventType BasicReaction(INetworkRequest request) { }

	private override INetworkResult BlackDeck.INetworkRequest.get_Result() { }

	public abstract string get_AnalyticsName() { }

	[CompilerGenerated]
	public int get_Attempts() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override IError get_Error() { }

	[CompilerGenerated]
	public Func<NetworkEventType> get_ErrorReactionStrategy() { }

	public override bool get_IsCheck() { }

	public override bool get_IsOk() { }

	[CompilerGenerated]
	public TResult get_Result() { }

	public abstract UniTask Send(CancellationToken token) { }

	[CompilerGenerated]
	protected void set_Attempts(int value) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override void set_Error(IError value) { }

	[CompilerGenerated]
	public void set_ErrorReactionStrategy(Func<NetworkEventType> value) { }

	[CompilerGenerated]
	protected void set_Result(TResult value) { }

	public override NetworkEventType WhatToDoWithError() { }

}

