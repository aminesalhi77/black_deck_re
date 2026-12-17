namespace Cysharp.Threading.Tasks;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
internal class SingleConsumerUnboundedChannel : Channel<T>
{
	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	private sealed class SingleConsumerUnboundedChannelReader : ChannelReader<T>, IUniTaskSource<Boolean>, IUniTaskSource, IValueTaskSource, IValueTaskSource<Boolean>
	{
		[Nullable(0)]
		private sealed class ReadAllAsyncEnumerable : IUniTaskAsyncEnumerable<T>, IUniTaskAsyncEnumerator<T>, IUniTaskAsyncDisposable
		{
			private readonly Action<Object> CancellationCallback1Delegate; //Field offset: 0x0
			private readonly Action<Object> CancellationCallback2Delegate; //Field offset: 0x0
			[Nullable(new IL2CPP_TYPE_U1[] {1, 0})]
			private readonly SingleConsumerUnboundedChannelReader<T> parent; //Field offset: 0x0
			private CancellationToken cancellationToken1; //Field offset: 0x0
			private CancellationToken cancellationToken2; //Field offset: 0x0
			private CancellationTokenRegistration cancellationTokenRegistration1; //Field offset: 0x0
			private CancellationTokenRegistration cancellationTokenRegistration2; //Field offset: 0x0
			private T current; //Field offset: 0x0
			private bool cacheValue; //Field offset: 0x0
			private bool running; //Field offset: 0x0

			public override T Current
			{
				 get { } //Length: 56
			}

			public ReadAllAsyncEnumerable(SingleConsumerUnboundedChannelReader<T> parent, CancellationToken cancellationToken) { }

			private static void CancellationCallback1(object state) { }

			private static void CancellationCallback2(object state) { }

			public override UniTask DisposeAsync() { }

			public override T get_Current() { }

			public override IUniTaskAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = null) { }

			[NullableContext(0)]
			public override UniTask<Boolean> MoveNextAsync() { }

		}

		private readonly Action<Object> CancellationCallbackDelegate; //Field offset: 0x0
		private readonly SingleConsumerUnboundedChannel<T> parent; //Field offset: 0x0
		private CancellationToken cancellationToken; //Field offset: 0x0
		private CancellationTokenRegistration cancellationTokenRegistration; //Field offset: 0x0
		[Nullable(0)]
		private UniTaskCompletionSourceCore<Boolean> core; //Field offset: 0x0
		internal bool isWaiting; //Field offset: 0x0

		public SingleConsumerUnboundedChannelReader(SingleConsumerUnboundedChannel<T> parent) { }

		private static void CancellationCallback(object state) { }

		private override void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token) { }

		private override UniTaskStatus Cysharp.Threading.Tasks.IUniTaskSource.GetStatus(short token) { }

		private override void Cysharp.Threading.Tasks.IUniTaskSource.OnCompleted(Action<Object> continuation, object state, short token) { }

		private override UniTaskStatus Cysharp.Threading.Tasks.IUniTaskSource.UnsafeGetStatus() { }

		private override bool Cysharp.Threading.Tasks.IUniTaskSource<System.Boolean>.GetResult(short token) { }

		public virtual IUniTaskAsyncEnumerable<T> ReadAllAsync(CancellationToken cancellationToken = null) { }

		public void SingalCancellation(CancellationToken cancellationToken) { }

		public void SingalCompleted(Exception error) { }

		public void SingalContinuation() { }

		public virtual bool TryRead(out T item) { }

		[NullableContext(0)]
		public virtual UniTask<Boolean> WaitToReadAsync(CancellationToken cancellationToken) { }

	}

	[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
	private sealed class SingleConsumerUnboundedChannelWriter : ChannelWriter<T>
	{
		private readonly SingleConsumerUnboundedChannel<T> parent; //Field offset: 0x0

		public SingleConsumerUnboundedChannelWriter(SingleConsumerUnboundedChannel<T> parent) { }

		public virtual bool TryComplete(Exception error = null) { }

		public virtual bool TryWrite(T item) { }

	}

	private readonly Queue<T> items; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {1, 0})]
	private readonly SingleConsumerUnboundedChannelReader<T> readerSource; //Field offset: 0x0
	private UniTaskCompletionSource completedTaskSource; //Field offset: 0x0
	private UniTask completedTask; //Field offset: 0x0
	private Exception completionError; //Field offset: 0x0
	private bool closed; //Field offset: 0x0

	public SingleConsumerUnboundedChannel`1() { }

}

