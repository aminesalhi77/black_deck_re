using System.Collections.Generic;
using System.Diagnostics;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using System.Threading;
using System.Threading.Tasks;

namespace System.Text.Json;

[DebuggerDisplay("Path:{PropertyPath()} Current: ConverterStrategy.{ConverterStrategy.JsonTypeInfo.PropertyInfoForTypeInfo.ConverterStrategy}, {Current.JsonTypeInfo.Type.Name}")]
internal struct WriteStack
{
	public WriteStackFrame Current;

	private WriteStackFrame[] _stack;

	private int _count;

	private int _continuationCount;

	public CancellationToken CancellationToken;

	public bool SuppressFlush;

	public Task PendingTask;

	public List<IAsyncDisposable> CompletedAsyncDisposables;

	public int FlushThreshold;

	public ReferenceResolver ReferenceResolver;

	public bool SupportContinuation;

	public string BoxedStructReferenceId;

	public bool IsContinuation => false;

	private void EnsurePushCapacity()
	{
	}

	public JsonConverter Initialize(Type type, JsonSerializerOptions options, bool supportContinuation)
	{
		return null;
	}

	internal JsonConverter Initialize(JsonTypeInfo jsonTypeInfo, bool supportContinuation)
	{
		return null;
	}

	public void Push()
	{
	}

	public void Pop(bool success)
	{
	}

	public void AddCompletedAsyncDisposable(IAsyncDisposable asyncDisposable)
	{
	}

	public void DisposePendingDisposablesOnException()
	{
	}

	public string PropertyPath()
	{
		return null;
	}
}
