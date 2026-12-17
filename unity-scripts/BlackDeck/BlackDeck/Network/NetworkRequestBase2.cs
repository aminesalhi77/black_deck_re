using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck.Network;

public abstract class NetworkRequestBase2<TResult> : INetworkRequest where TResult : notnull, INetworkResult
{
	protected const int AttemptDelay = 500;

	protected const int DelayCap = 20000;

	public int Attempts { get; protected set; }

	public TResult Result { get; protected set; }

	public IError? Error { get; set; }

	INetworkResult INetworkRequest.Result => null;

	public bool IsOk => false;

	public abstract string AnalyticsName { get; }

	public virtual bool IsCheck => false;

	public Func<NetworkEventType> ErrorReactionStrategy { get; set; }

	public NetworkEventType WhatToDoWithError()
	{
		return NetworkEventType.WaitShow;
	}

	public abstract UniTask Send(CancellationToken token);

	public static NetworkEventType BasicReaction(INetworkRequest request)
	{
		return NetworkEventType.WaitShow;
	}
}
