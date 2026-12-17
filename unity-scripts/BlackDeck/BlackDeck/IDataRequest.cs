using System;
using Newtonsoft.Json;

namespace BlackDeck;

public interface IDataRequest
{
	bool IsForced { get; }

	bool Success { get; set; }

	string Error { get; set; }

	bool IsFinished { get; }

	bool IsNeedLogs { get; }

	[JsonIgnore]
	IDataRequestResult Result { get; }

	string OperationId { get; }

	void InvokeOnComplete();

	void InvokeOnError();

	void SetupSeed(int seed);
}
public interface IDataRequest<TRequest, TResult> : IDataRequest where TRequest : notnull where TResult : notnull, IDataRequestResult
{
	[JsonIgnore]
	new TResult Result { get; set; }

	[JsonIgnore]
	Action<TRequest> OnComplete { get; set; }

	[JsonIgnore]
	Action<TRequest> OnError { get; set; }
}
