namespace Cysharp.Threading.Tasks;

[Extension]
[Nullable(0)]
[NullableContext(1)]
public static class UnityAsyncExtensions
{
	[Nullable(0)]
	private sealed class AssetBundleRequestConfiguredSource : IUniTaskSource<Object>, IUniTaskSource, IValueTaskSource, IValueTaskSource<Object>, IPlayerLoopItem, ITaskPoolNode<AssetBundleRequestConfiguredSource>
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			[Nullable(0)]
			public static readonly <>c <>9; //Field offset: 0x0
			[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
			public static Action<Object> <>9__14_0; //Field offset: 0x8

			private static <>c() { }

			public <>c() { }

			internal int <.cctor>b__4_0() { }

			internal void <Create>b__14_0(object state) { }

		}

		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private static TaskPool<AssetBundleRequestConfiguredSource> pool; //Field offset: 0x0
		private AssetBundleRequestConfiguredSource nextNode; //Field offset: 0x10
		private AssetBundleRequest asyncOperation; //Field offset: 0x18
		private IProgress<Single> progress; //Field offset: 0x20
		private CancellationToken cancellationToken; //Field offset: 0x28
		private CancellationTokenRegistration cancellationTokenRegistration; //Field offset: 0x30
		private bool cancelImmediately; //Field offset: 0x48
		private bool completed; //Field offset: 0x49
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private UniTaskCompletionSourceCore<Object> core; //Field offset: 0x50
		private Action<AsyncOperation> continuationAction; //Field offset: 0x78

		public override AssetBundleRequestConfiguredSource NextNode
		{
			 get { } //Length: 8
		}

		private static AssetBundleRequestConfiguredSource() { }

		private AssetBundleRequestConfiguredSource() { }

		private void Continuation(AsyncOperation _) { }

		public static IUniTaskSource<Object> Create(AssetBundleRequest asyncOperation, PlayerLoopTiming timing, IProgress<Single> progress, CancellationToken cancellationToken, bool cancelImmediately, out short token) { }

		private override void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token) { }

		public override AssetBundleRequestConfiguredSource get_NextNode() { }

		public override object GetResult(short token) { }

		public override UniTaskStatus GetStatus(short token) { }

		public override bool MoveNext() { }

		public override void OnCompleted(Action<Object> continuation, object state, short token) { }

		private bool TryReturn() { }

		public override UniTaskStatus UnsafeGetStatus() { }

	}

	[Nullable(0)]
	internal struct AsyncOperationAwaiter : ICriticalNotifyCompletion
	{
		private AsyncOperation asyncOperation; //Field offset: 0x0
		private Action<AsyncOperation> continuationAction; //Field offset: 0x8

		public bool IsCompleted
		{
			 get { } //Length: 28
		}

		public AsyncOperationAwaiter(AsyncOperation asyncOperation) { }

		public bool get_IsCompleted() { }

		public void GetResult() { }

		public override void UnsafeOnCompleted(Action continuation) { }

	}

	[Nullable(0)]
	private sealed class AsyncOperationConfiguredSource : IUniTaskSource, IValueTaskSource, IPlayerLoopItem, ITaskPoolNode<AsyncOperationConfiguredSource>
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			[Nullable(0)]
			public static readonly <>c <>9; //Field offset: 0x0
			[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
			public static Action<Object> <>9__14_0; //Field offset: 0x8

			private static <>c() { }

			public <>c() { }

			internal int <.cctor>b__4_0() { }

			internal void <Create>b__14_0(object state) { }

		}

		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private static TaskPool<AsyncOperationConfiguredSource> pool; //Field offset: 0x0
		private AsyncOperationConfiguredSource nextNode; //Field offset: 0x10
		private AsyncOperation asyncOperation; //Field offset: 0x18
		private IProgress<Single> progress; //Field offset: 0x20
		private CancellationToken cancellationToken; //Field offset: 0x28
		private CancellationTokenRegistration cancellationTokenRegistration; //Field offset: 0x30
		private bool cancelImmediately; //Field offset: 0x48
		private bool completed; //Field offset: 0x49
		[Nullable(0)]
		private UniTaskCompletionSourceCore<AsyncUnit> core; //Field offset: 0x50
		private Action<AsyncOperation> continuationAction; //Field offset: 0x78

		public override AsyncOperationConfiguredSource NextNode
		{
			 get { } //Length: 8
		}

		private static AsyncOperationConfiguredSource() { }

		private AsyncOperationConfiguredSource() { }

		private void Continuation(AsyncOperation _) { }

		public static IUniTaskSource Create(AsyncOperation asyncOperation, PlayerLoopTiming timing, IProgress<Single> progress, CancellationToken cancellationToken, bool cancelImmediately, out short token) { }

		public override AsyncOperationConfiguredSource get_NextNode() { }

		public override void GetResult(short token) { }

		public override UniTaskStatus GetStatus(short token) { }

		public override bool MoveNext() { }

		public override void OnCompleted(Action<Object> continuation, object state, short token) { }

		private bool TryReturn() { }

		public override UniTaskStatus UnsafeGetStatus() { }

	}

	[Nullable(0)]
	private sealed class ResourceRequestConfiguredSource : IUniTaskSource<Object>, IUniTaskSource, IValueTaskSource, IValueTaskSource<Object>, IPlayerLoopItem, ITaskPoolNode<ResourceRequestConfiguredSource>
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			[Nullable(0)]
			public static readonly <>c <>9; //Field offset: 0x0
			[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
			public static Action<Object> <>9__14_0; //Field offset: 0x8

			private static <>c() { }

			public <>c() { }

			internal int <.cctor>b__4_0() { }

			internal void <Create>b__14_0(object state) { }

		}

		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private static TaskPool<ResourceRequestConfiguredSource> pool; //Field offset: 0x0
		private ResourceRequestConfiguredSource nextNode; //Field offset: 0x10
		private ResourceRequest asyncOperation; //Field offset: 0x18
		private IProgress<Single> progress; //Field offset: 0x20
		private CancellationToken cancellationToken; //Field offset: 0x28
		private CancellationTokenRegistration cancellationTokenRegistration; //Field offset: 0x30
		private bool cancelImmediately; //Field offset: 0x48
		private bool completed; //Field offset: 0x49
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private UniTaskCompletionSourceCore<Object> core; //Field offset: 0x50
		private Action<AsyncOperation> continuationAction; //Field offset: 0x78

		public override ResourceRequestConfiguredSource NextNode
		{
			 get { } //Length: 8
		}

		private static ResourceRequestConfiguredSource() { }

		private ResourceRequestConfiguredSource() { }

		private void Continuation(AsyncOperation _) { }

		public static IUniTaskSource<Object> Create(ResourceRequest asyncOperation, PlayerLoopTiming timing, IProgress<Single> progress, CancellationToken cancellationToken, bool cancelImmediately, out short token) { }

		private override void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token) { }

		public override ResourceRequestConfiguredSource get_NextNode() { }

		public override object GetResult(short token) { }

		public override UniTaskStatus GetStatus(short token) { }

		public override bool MoveNext() { }

		public override void OnCompleted(Action<Object> continuation, object state, short token) { }

		private bool TryReturn() { }

		public override UniTaskStatus UnsafeGetStatus() { }

	}

	[Nullable(0)]
	internal struct UnityWebRequestAsyncOperationAwaiter : ICriticalNotifyCompletion
	{
		private UnityWebRequestAsyncOperation asyncOperation; //Field offset: 0x0
		private Action<AsyncOperation> continuationAction; //Field offset: 0x8

		public bool IsCompleted
		{
			 get { } //Length: 28
		}

		public UnityWebRequestAsyncOperationAwaiter(UnityWebRequestAsyncOperation asyncOperation) { }

		public bool get_IsCompleted() { }

		public UnityWebRequest GetResult() { }

		public override void UnsafeOnCompleted(Action continuation) { }

	}

	[Nullable(0)]
	private sealed class UnityWebRequestAsyncOperationConfiguredSource : IUniTaskSource<UnityWebRequest>, IUniTaskSource, IValueTaskSource, IValueTaskSource<UnityWebRequest>, IPlayerLoopItem, ITaskPoolNode<UnityWebRequestAsyncOperationConfiguredSource>
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			[Nullable(0)]
			public static readonly <>c <>9; //Field offset: 0x0
			[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
			public static Action<Object> <>9__14_0; //Field offset: 0x8

			private static <>c() { }

			public <>c() { }

			internal int <.cctor>b__4_0() { }

			internal void <Create>b__14_0(object state) { }

		}

		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private static TaskPool<UnityWebRequestAsyncOperationConfiguredSource> pool; //Field offset: 0x0
		private UnityWebRequestAsyncOperationConfiguredSource nextNode; //Field offset: 0x10
		private UnityWebRequestAsyncOperation asyncOperation; //Field offset: 0x18
		private IProgress<Single> progress; //Field offset: 0x20
		private CancellationToken cancellationToken; //Field offset: 0x28
		private CancellationTokenRegistration cancellationTokenRegistration; //Field offset: 0x30
		private bool cancelImmediately; //Field offset: 0x48
		private bool completed; //Field offset: 0x49
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		private UniTaskCompletionSourceCore<UnityWebRequest> core; //Field offset: 0x50
		private Action<AsyncOperation> continuationAction; //Field offset: 0x78

		public override UnityWebRequestAsyncOperationConfiguredSource NextNode
		{
			 get { } //Length: 8
		}

		private static UnityWebRequestAsyncOperationConfiguredSource() { }

		private UnityWebRequestAsyncOperationConfiguredSource() { }

		private void Continuation(AsyncOperation _) { }

		public static IUniTaskSource<UnityWebRequest> Create(UnityWebRequestAsyncOperation asyncOperation, PlayerLoopTiming timing, IProgress<Single> progress, CancellationToken cancellationToken, bool cancelImmediately, out short token) { }

		private override void Cysharp.Threading.Tasks.IUniTaskSource.GetResult(short token) { }

		public override UnityWebRequestAsyncOperationConfiguredSource get_NextNode() { }

		public override UnityWebRequest GetResult(short token) { }

		public override UniTaskStatus GetStatus(short token) { }

		public override bool MoveNext() { }

		public override void OnCompleted(Action<Object> continuation, object state, short token) { }

		private bool TryReturn() { }

		public override UniTaskStatus UnsafeGetStatus() { }

	}


	[Extension]
	public static AsyncOperationAwaiter GetAwaiter(AsyncOperation asyncOperation) { }

	[Extension]
	public static UnityWebRequestAsyncOperationAwaiter GetAwaiter(UnityWebRequestAsyncOperation asyncOperation) { }

	[Extension]
	public static UniTask ToUniTask(AsyncOperation asyncOperation, IProgress<Single> progress = null, PlayerLoopTiming timing = 8, CancellationToken cancellationToken = null, bool cancelImmediately = false) { }

	[Extension]
	public static UniTask<Object> ToUniTask(ResourceRequest asyncOperation, IProgress<Single> progress = null, PlayerLoopTiming timing = 8, CancellationToken cancellationToken = null, bool cancelImmediately = false) { }

	[Extension]
	public static UniTask<Object> ToUniTask(AssetBundleRequest asyncOperation, IProgress<Single> progress = null, PlayerLoopTiming timing = 8, CancellationToken cancellationToken = null, bool cancelImmediately = false) { }

	[Extension]
	public static UniTask<UnityWebRequest> ToUniTask(UnityWebRequestAsyncOperation asyncOperation, IProgress<Single> progress = null, PlayerLoopTiming timing = 8, CancellationToken cancellationToken = null, bool cancelImmediately = false) { }

	[Extension]
	public static UniTask<Object> WithCancellation(ResourceRequest asyncOperation, CancellationToken cancellationToken) { }

	[Extension]
	public static UniTask<UnityWebRequest> WithCancellation(UnityWebRequestAsyncOperation asyncOperation, CancellationToken cancellationToken) { }

	[Extension]
	public static UniTask<UnityWebRequest> WithCancellation(UnityWebRequestAsyncOperation asyncOperation, CancellationToken cancellationToken, bool cancelImmediately) { }

}

