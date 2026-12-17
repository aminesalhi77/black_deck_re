using System;
using Newtonsoft.Json;

namespace BlackDeck;

public abstract class BaseRequest<TRequest, TResult> : IDataRequest<TRequest, TResult>, IDataRequest where TRequest : notnull, BaseRequest<TRequest, TResult> where TResult : notnull, IDataRequestResult, new()
{
	[JsonProperty("date_time")]
	private DateTime _dateTime;

	[JsonProperty("is_forced")]
	public virtual bool IsForced => false;

	[JsonProperty("operation_id")]
	public virtual string OperationId => null;

	[JsonProperty("is_need_logs")]
	public virtual bool IsNeedLogs => false;

	[JsonProperty("random_seed")]
	public int RandomSeed { get; private set; }

	[JsonIgnore]
	public DateTime DateTime => default;

	[JsonIgnore]
	public bool Success { get; set; }

	[JsonIgnore]
	public bool IsFinished => false;

	[JsonIgnore]
	public string Error { get; set; }

	[JsonIgnore]
	IDataRequestResult IDataRequest.Result => null;

	[JsonIgnore]
	public TResult Result { get; set; }

	[JsonIgnore]
	public Action<TRequest> OnComplete { get; set; }

	[JsonIgnore]
	public Action<TRequest> OnError { get; set; }

	public void InvokeOnComplete()
	{
	}

	public void InvokeOnError()
	{
	}

	public void SetupSeed(int seed)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
