using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface INetworkRequest
{
	INetworkResult Result { get; }

	IError? Error { get; set; }

	bool IsOk { get; }

	string AnalyticsName { get; }

	bool IsCheck { get; }

	UniTask Send(CancellationToken token);

	NetworkEventType WhatToDoWithError();
}
