using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks.Sources;
using Cysharp.Threading.Tasks.CompilerServices;
using Cysharp.Threading.Tasks.Internal;
using UnityEngine;

namespace Cysharp.Threading.Tasks;

[StructLayout((LayoutKind)3)]
[AsyncMethodBuilder(typeof(AsyncUniTaskMethodBuilder))]
public readonly struct UniTask(IUniTaskSource source, short token)
{
	private sealed class IsCanceledSource : IUniTaskSource<bool>, IUniTaskSource, IValueTaskSource, IValueTaskSource<bool>
	{
		private readonly IUniTaskSource source;

		public IsCanceledSource(IUniTaskSource source)
		{
		}

		public bool GetResult(short token)
		{
			return false;
		}

		void IUniTaskSource.GetResult(short token)
		{
		}

		public UniTaskStatus GetStatus(short token)
		{
			return UniTaskStatus.Pending;
		}

		public UniTaskStatus UnsafeGetStatus()
		{
			return UniTaskStatus.Pending;
		}

		public void OnCompleted(Action<object> continuation, object state, short token)
		{
		}
	}

	public readonly struct Awaiter(in UniTask task) : ICriticalNotifyCompletion
	{
		private readonly UniTask task = default;

		public bool IsCompleted
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			[DebuggerHidden]
			get
			{
				return false;
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[DebuggerHidden]
		public void GetResult()
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[DebuggerHidden]
		public void UnsafeOnCompleted(Action continuation)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[DebuggerHidden]
		public void SourceOnCompleted(Action<object> continuation, object state)
		{
		}
	}

	private sealed class YieldPromise : IUniTaskSource, IValueTaskSource, IPlayerLoopItem, ITaskPoolNode<YieldPromise>
	{
		private static TaskPool<YieldPromise> pool;

		private YieldPromise nextNode;

		private CancellationToken cancellationToken;

		private CancellationTokenRegistration cancellationTokenRegistration;

		private bool cancelImmediately;

		private UniTaskCompletionSourceCore<object> core;

		public ref YieldPromise NextNode
		{
			get
			{
				throw null;
			}
		}

		static YieldPromise()
		{
		}

		private YieldPromise()
		{
		}

		public static IUniTaskSource Create(PlayerLoopTiming timing, CancellationToken cancellationToken, bool cancelImmediately, out short token)
		{
			token = default;
			return null;
		}

		public void GetResult(short token)
		{
		}

		public UniTaskStatus GetStatus(short token)
		{
			return UniTaskStatus.Pending;
		}

		public UniTaskStatus UnsafeGetStatus()
		{
			return UniTaskStatus.Pending;
		}

		public void OnCompleted(Action<object> continuation, object state, short token)
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		private bool TryReturn()
		{
			return false;
		}
	}

	private sealed class NextFramePromise : IUniTaskSource, IValueTaskSource, IPlayerLoopItem, ITaskPoolNode<NextFramePromise>
	{
		private static TaskPool<NextFramePromise> pool;

		private NextFramePromise nextNode;

		private int frameCount;

		private UniTaskCompletionSourceCore<AsyncUnit> core;

		private CancellationToken cancellationToken;

		private CancellationTokenRegistration cancellationTokenRegistration;

		private bool cancelImmediately;

		public ref NextFramePromise NextNode
		{
			get
			{
				throw null;
			}
		}

		static NextFramePromise()
		{
		}

		private NextFramePromise()
		{
		}

		public static IUniTaskSource Create(PlayerLoopTiming timing, CancellationToken cancellationToken, bool cancelImmediately, out short token)
		{
			token = default;
			return null;
		}

		public void GetResult(short token)
		{
		}

		public UniTaskStatus GetStatus(short token)
		{
			return UniTaskStatus.Pending;
		}

		public UniTaskStatus UnsafeGetStatus()
		{
			return UniTaskStatus.Pending;
		}

		public void OnCompleted(Action<object> continuation, object state, short token)
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		private bool TryReturn()
		{
			return false;
		}
	}

	private sealed class WaitForEndOfFramePromise : IUniTaskSource, IValueTaskSource, ITaskPoolNode<WaitForEndOfFramePromise>, IEnumerator
	{
		private static TaskPool<WaitForEndOfFramePromise> pool;

		private WaitForEndOfFramePromise nextNode;

		private UniTaskCompletionSourceCore<object> core;

		private CancellationToken cancellationToken;

		private CancellationTokenRegistration cancellationTokenRegistration;

		private bool cancelImmediately;

		private static readonly WaitForEndOfFrame waitForEndOfFrameYieldInstruction;

		private bool isFirst;

		public ref WaitForEndOfFramePromise NextNode
		{
			get
			{
				throw null;
			}
		}

		object IEnumerator.Current => null;

		static WaitForEndOfFramePromise()
		{
		}

		private WaitForEndOfFramePromise()
		{
		}

		public static IUniTaskSource Create(MonoBehaviour coroutineRunner, CancellationToken cancellationToken, bool cancelImmediately, out short token)
		{
			token = default;
			return null;
		}

		public void GetResult(short token)
		{
		}

		public UniTaskStatus GetStatus(short token)
		{
			return UniTaskStatus.Pending;
		}

		public UniTaskStatus UnsafeGetStatus()
		{
			return UniTaskStatus.Pending;
		}

		public void OnCompleted(Action<object> continuation, object state, short token)
		{
		}

		private bool TryReturn()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			return false;
		}

		public void Reset()
		{
		}
	}

	private sealed class DelayPromise : IUniTaskSource, IValueTaskSource, IPlayerLoopItem, ITaskPoolNode<DelayPromise>
	{
		private static TaskPool<DelayPromise> pool;

		private DelayPromise nextNode;

		private int initialFrame;

		private float delayTimeSpan;

		private float elapsed;

		private CancellationToken cancellationToken;

		private CancellationTokenRegistration cancellationTokenRegistration;

		private bool cancelImmediately;

		private UniTaskCompletionSourceCore<object> core;

		public ref DelayPromise NextNode
		{
			get
			{
				throw null;
			}
		}

		static DelayPromise()
		{
		}

		private DelayPromise()
		{
		}

		public static IUniTaskSource Create(TimeSpan delayTimeSpan, PlayerLoopTiming timing, CancellationToken cancellationToken, bool cancelImmediately, out short token)
		{
			token = default;
			return null;
		}

		public void GetResult(short token)
		{
		}

		public UniTaskStatus GetStatus(short token)
		{
			return UniTaskStatus.Pending;
		}

		public UniTaskStatus UnsafeGetStatus()
		{
			return UniTaskStatus.Pending;
		}

		public void OnCompleted(Action<object> continuation, object state, short token)
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		private bool TryReturn()
		{
			return false;
		}
	}

	private sealed class DelayIgnoreTimeScalePromise : IUniTaskSource, IValueTaskSource, IPlayerLoopItem, ITaskPoolNode<DelayIgnoreTimeScalePromise>
	{
		private static TaskPool<DelayIgnoreTimeScalePromise> pool;

		private DelayIgnoreTimeScalePromise nextNode;

		private float delayFrameTimeSpan;

		private float elapsed;

		private int initialFrame;

		private CancellationToken cancellationToken;

		private CancellationTokenRegistration cancellationTokenRegistration;

		private bool cancelImmediately;

		private UniTaskCompletionSourceCore<object> core;

		public ref DelayIgnoreTimeScalePromise NextNode
		{
			get
			{
				throw null;
			}
		}

		static DelayIgnoreTimeScalePromise()
		{
		}

		private DelayIgnoreTimeScalePromise()
		{
		}

		public static IUniTaskSource Create(TimeSpan delayFrameTimeSpan, PlayerLoopTiming timing, CancellationToken cancellationToken, bool cancelImmediately, out short token)
		{
			token = default;
			return null;
		}

		public void GetResult(short token)
		{
		}

		public UniTaskStatus GetStatus(short token)
		{
			return UniTaskStatus.Pending;
		}

		public UniTaskStatus UnsafeGetStatus()
		{
			return UniTaskStatus.Pending;
		}

		public void OnCompleted(Action<object> continuation, object state, short token)
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		private bool TryReturn()
		{
			return false;
		}
	}

	private sealed class DelayRealtimePromise : IUniTaskSource, IValueTaskSource, IPlayerLoopItem, ITaskPoolNode<DelayRealtimePromise>
	{
		private static TaskPool<DelayRealtimePromise> pool;

		private DelayRealtimePromise nextNode;

		private long delayTimeSpanTicks;

		private ValueStopwatch stopwatch;

		private CancellationToken cancellationToken;

		private CancellationTokenRegistration cancellationTokenRegistration;

		private bool cancelImmediately;

		private UniTaskCompletionSourceCore<AsyncUnit> core;

		public ref DelayRealtimePromise NextNode
		{
			get
			{
				throw null;
			}
		}

		static DelayRealtimePromise()
		{
		}

		private DelayRealtimePromise()
		{
		}

		public static IUniTaskSource Create(TimeSpan delayTimeSpan, PlayerLoopTiming timing, CancellationToken cancellationToken, bool cancelImmediately, out short token)
		{
			token = default;
			return null;
		}

		public void GetResult(short token)
		{
		}

		public UniTaskStatus GetStatus(short token)
		{
			return UniTaskStatus.Pending;
		}

		public UniTaskStatus UnsafeGetStatus()
		{
			return UniTaskStatus.Pending;
		}

		public void OnCompleted(Action<object> continuation, object state, short token)
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		private bool TryReturn()
		{
			return false;
		}
	}

	private static class CanceledUniTaskCache<T>
	{
		public static readonly UniTask<T> Task;

		static CanceledUniTaskCache()
		{
		}
	}

	private sealed class ExceptionResultSource : IUniTaskSource, IValueTaskSource
	{
		private readonly ExceptionDispatchInfo exception;

		private bool calledGet;

		public ExceptionResultSource(Exception exception)
		{
		}

		public void GetResult(short token)
		{
		}

		public UniTaskStatus GetStatus(short token)
		{
			return UniTaskStatus.Pending;
		}

		public UniTaskStatus UnsafeGetStatus()
		{
			return UniTaskStatus.Pending;
		}

		public void OnCompleted(Action<object> continuation, object state, short token)
		{
		}

		~ExceptionResultSource()
		{
		}
	}

	private sealed class ExceptionResultSource<T> : IUniTaskSource<T>, IUniTaskSource, IValueTaskSource, IValueTaskSource<T> where T : notnull
	{
		private readonly ExceptionDispatchInfo exception;

		private bool calledGet;

		public ExceptionResultSource(Exception exception)
		{
		}

		public T GetResult(short token)
		{
			return default;
		}

		void IUniTaskSource.GetResult(short token)
		{
		}

		public UniTaskStatus GetStatus(short token)
		{
			return UniTaskStatus.Pending;
		}

		public UniTaskStatus UnsafeGetStatus()
		{
			return UniTaskStatus.Pending;
		}

		public void OnCompleted(Action<object> continuation, object state, short token)
		{
		}

		~ExceptionResultSource()
		{
		}
	}

	private sealed class CanceledResultSource : IUniTaskSource, IValueTaskSource
	{
		private readonly CancellationToken cancellationToken;

		public CanceledResultSource(CancellationToken cancellationToken)
		{
		}

		public void GetResult(short token)
		{
		}

		public UniTaskStatus GetStatus(short token)
		{
			return UniTaskStatus.Pending;
		}

		public UniTaskStatus UnsafeGetStatus()
		{
			return UniTaskStatus.Pending;
		}

		public void OnCompleted(Action<object> continuation, object state, short token)
		{
		}
	}

	private sealed class CanceledResultSource<T> : IUniTaskSource<T>, IUniTaskSource, IValueTaskSource, IValueTaskSource<T>
	{
		private readonly CancellationToken cancellationToken;

		public CanceledResultSource(CancellationToken cancellationToken)
		{
		}

		public T GetResult(short token)
		{
			return default;
		}

		void IUniTaskSource.GetResult(short token)
		{
		}

		public UniTaskStatus GetStatus(short token)
		{
			return UniTaskStatus.Pending;
		}

		public UniTaskStatus UnsafeGetStatus()
		{
			return UniTaskStatus.Pending;
		}

		public void OnCompleted(Action<object> continuation, object state, short token)
		{
		}
	}

	private sealed class WaitUntilPromise : IUniTaskSource, IValueTaskSource, IPlayerLoopItem, ITaskPoolNode<WaitUntilPromise>
	{
		private static TaskPool<WaitUntilPromise> pool;

		private WaitUntilPromise nextNode;

		private Func<bool> predicate;

		private CancellationToken cancellationToken;

		private CancellationTokenRegistration cancellationTokenRegistration;

		private bool cancelImmediately;

		private UniTaskCompletionSourceCore<object> core;

		public ref WaitUntilPromise NextNode
		{
			get
			{
				throw null;
			}
		}

		static WaitUntilPromise()
		{
		}

		private WaitUntilPromise()
		{
		}

		public static IUniTaskSource Create(Func<bool> predicate, PlayerLoopTiming timing, CancellationToken cancellationToken, bool cancelImmediately, out short token)
		{
			token = default;
			return null;
		}

		public void GetResult(short token)
		{
		}

		public UniTaskStatus GetStatus(short token)
		{
			return UniTaskStatus.Pending;
		}

		public UniTaskStatus UnsafeGetStatus()
		{
			return UniTaskStatus.Pending;
		}

		public void OnCompleted(Action<object> continuation, object state, short token)
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		private bool TryReturn()
		{
			return false;
		}
	}

	private sealed class WaitWhilePromise : IUniTaskSource, IValueTaskSource, IPlayerLoopItem, ITaskPoolNode<WaitWhilePromise>
	{
		private static TaskPool<WaitWhilePromise> pool;

		private WaitWhilePromise nextNode;

		private Func<bool> predicate;

		private CancellationToken cancellationToken;

		private CancellationTokenRegistration cancellationTokenRegistration;

		private bool cancelImmediately;

		private UniTaskCompletionSourceCore<object> core;

		public ref WaitWhilePromise NextNode
		{
			get
			{
				throw null;
			}
		}

		static WaitWhilePromise()
		{
		}

		private WaitWhilePromise()
		{
		}

		public static IUniTaskSource Create(Func<bool> predicate, PlayerLoopTiming timing, CancellationToken cancellationToken, bool cancelImmediately, out short token)
		{
			token = default;
			return null;
		}

		public void GetResult(short token)
		{
		}

		public UniTaskStatus GetStatus(short token)
		{
			return UniTaskStatus.Pending;
		}

		public UniTaskStatus UnsafeGetStatus()
		{
			return UniTaskStatus.Pending;
		}

		public void OnCompleted(Action<object> continuation, object state, short token)
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		private bool TryReturn()
		{
			return false;
		}
	}

	private sealed class WhenAllPromise<T> : IUniTaskSource<T[]>, IUniTaskSource, IValueTaskSource, IValueTaskSource<T[]> where T : notnull
	{
		private T[] result;

		private int completeCount;

		private UniTaskCompletionSourceCore<T[]> core;

		public WhenAllPromise(UniTask<T>[] tasks, int tasksLength)
		{
		}

		private static void TryInvokeContinuation(WhenAllPromise<T> self, in UniTask<T>.Awaiter awaiter, int i)
		{
		}

		public T[] GetResult(short token)
		{
			return null;
		}

		void IUniTaskSource.GetResult(short token)
		{
		}

		public UniTaskStatus GetStatus(short token)
		{
			return UniTaskStatus.Pending;
		}

		public UniTaskStatus UnsafeGetStatus()
		{
			return UniTaskStatus.Pending;
		}

		public void OnCompleted(Action<object> continuation, object state, short token)
		{
		}
	}

	private sealed class WhenAllPromise : IUniTaskSource, IValueTaskSource
	{
		private int completeCount;

		private int tasksLength;

		private UniTaskCompletionSourceCore<AsyncUnit> core;

		public WhenAllPromise(UniTask[] tasks, int tasksLength)
		{
		}

		private static void TryInvokeContinuation(WhenAllPromise self, in Awaiter awaiter)
		{
		}

		public void GetResult(short token)
		{
		}

		public UniTaskStatus GetStatus(short token)
		{
			return UniTaskStatus.Pending;
		}

		public UniTaskStatus UnsafeGetStatus()
		{
			return UniTaskStatus.Pending;
		}

		public void OnCompleted(Action<object> continuation, object state, short token)
		{
		}
	}

	private sealed class WhenAllPromise<T1, T2, T3> : IUniTaskSource<(T1, T2, T3)>, IUniTaskSource, IValueTaskSource, IValueTaskSource<(T1, T2, T3)>
	{
		private T1 t1;

		private T2 t2;

		private T3 t3;

		private int completedCount;

		private UniTaskCompletionSourceCore<(T1, T2, T3)> core;

		public WhenAllPromise(UniTask<T1> task1, UniTask<T2> task2, UniTask<T3> task3)
		{
		}

		private static void TryInvokeContinuationT1(WhenAllPromise<T1, T2, T3> self, in UniTask<T1>.Awaiter awaiter)
		{
		}

		private static void TryInvokeContinuationT2(WhenAllPromise<T1, T2, T3> self, in UniTask<T2>.Awaiter awaiter)
		{
		}

		private static void TryInvokeContinuationT3(WhenAllPromise<T1, T2, T3> self, in UniTask<T3>.Awaiter awaiter)
		{
		}

		public (T1, T2, T3) GetResult(short token)
		{
			return default;
		}

		void IUniTaskSource.GetResult(short token)
		{
		}

		public UniTaskStatus GetStatus(short token)
		{
			return UniTaskStatus.Pending;
		}

		public UniTaskStatus UnsafeGetStatus()
		{
			return UniTaskStatus.Pending;
		}

		public void OnCompleted(Action<object> continuation, object state, short token)
		{
		}
	}

	private sealed class WhenAnyPromise<T1, T2> : IUniTaskSource<(int, T1, T2)>, IUniTaskSource, IValueTaskSource, IValueTaskSource<(int, T1, T2)>
	{
		private int completedCount;

		private UniTaskCompletionSourceCore<(int, T1 result1, T2 result2)> core;

		public WhenAnyPromise(UniTask<T1> task1, UniTask<T2> task2)
		{
		}

		private static void TryInvokeContinuationT1(WhenAnyPromise<T1, T2> self, in UniTask<T1>.Awaiter awaiter)
		{
		}

		private static void TryInvokeContinuationT2(WhenAnyPromise<T1, T2> self, in UniTask<T2>.Awaiter awaiter)
		{
		}

		public (int, T1, T2) GetResult(short token)
		{
			return default;
		}

		public UniTaskStatus GetStatus(short token)
		{
			return UniTaskStatus.Pending;
		}

		public void OnCompleted(Action<object> continuation, object state, short token)
		{
		}

		public UniTaskStatus UnsafeGetStatus()
		{
			return UniTaskStatus.Pending;
		}

		void IUniTaskSource.GetResult(short token)
		{
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CRunOnThreadPool_003Ed__103<T> : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<T> _003C_003Et__builder;

		public CancellationToken cancellationToken;

		public bool configureAwait;

		public Func<UniTask<T>> func;

		private SwitchToThreadPoolAwaitable.Awaiter _003C_003Eu__1;

		private object _003C_003E7__wrap1;

		private int _003C_003E7__wrap2;

		private T _003C_003E7__wrap3;

		private UniTask<T>.Awaiter _003C_003Eu__2;

		private YieldAwaitable.Awaiter _003C_003Eu__3;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CRunOnThreadPool_003Ed__98 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken cancellationToken;

		public bool configureAwait;

		public Action action;

		private SwitchToThreadPoolAwaitable.Awaiter _003C_003Eu__1;

		private object _003C_003E7__wrap1;

		private int _003C_003E7__wrap2;

		private YieldAwaitable.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private readonly IUniTaskSource source = null;

	private readonly short token = 0;

	private static readonly UniTask CanceledUniTask;

	public static readonly UniTask CompletedTask;

	public UniTaskStatus Status
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[DebuggerHidden]
		get
		{
			return UniTaskStatus.Pending;
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[DebuggerHidden]
	public Awaiter GetAwaiter()
	{
		return default;
	}

	public UniTask<bool> SuppressCancellationThrow()
	{
		return default;
	}

	public override string ToString()
	{
		return null;
	}

	public static YieldAwaitable Yield()
	{
		return default;
	}

	public static YieldAwaitable Yield(PlayerLoopTiming timing)
	{
		return default;
	}

	public static UniTask Yield(CancellationToken cancellationToken, bool cancelImmediately = false)
	{
		return default;
	}

	public static UniTask Yield(PlayerLoopTiming timing, CancellationToken cancellationToken, bool cancelImmediately = false)
	{
		return default;
	}

	public static UniTask NextFrame()
	{
		return default;
	}

	public static UniTask NextFrame(CancellationToken cancellationToken, bool cancelImmediately = false)
	{
		return default;
	}

	public static UniTask WaitForEndOfFrame(MonoBehaviour coroutineRunner, CancellationToken cancellationToken, bool cancelImmediately = false)
	{
		return default;
	}

	public static UniTask WaitForFixedUpdate(CancellationToken cancellationToken, bool cancelImmediately = false)
	{
		return default;
	}

	public static UniTask WaitForSeconds(float duration, bool ignoreTimeScale = false, PlayerLoopTiming delayTiming = PlayerLoopTiming.Update, CancellationToken cancellationToken = default(CancellationToken), bool cancelImmediately = false)
	{
		return default;
	}

	public static UniTask WaitForSeconds(int duration, bool ignoreTimeScale = false, PlayerLoopTiming delayTiming = PlayerLoopTiming.Update, CancellationToken cancellationToken = default(CancellationToken), bool cancelImmediately = false)
	{
		return default;
	}

	public static UniTask Delay(int millisecondsDelay, bool ignoreTimeScale = false, PlayerLoopTiming delayTiming = PlayerLoopTiming.Update, CancellationToken cancellationToken = default(CancellationToken), bool cancelImmediately = false)
	{
		return default;
	}

	public static UniTask Delay(TimeSpan delayTimeSpan, bool ignoreTimeScale = false, PlayerLoopTiming delayTiming = PlayerLoopTiming.Update, CancellationToken cancellationToken = default(CancellationToken), bool cancelImmediately = false)
	{
		return default;
	}

	public static UniTask Delay(int millisecondsDelay, DelayType delayType, PlayerLoopTiming delayTiming = PlayerLoopTiming.Update, CancellationToken cancellationToken = default(CancellationToken), bool cancelImmediately = false)
	{
		return default;
	}

	public static UniTask Delay(TimeSpan delayTimeSpan, DelayType delayType, PlayerLoopTiming delayTiming = PlayerLoopTiming.Update, CancellationToken cancellationToken = default(CancellationToken), bool cancelImmediately = false)
	{
		return default;
	}

	public static UniTask FromException(Exception ex)
	{
		return default;
	}

	public static UniTask<T> FromException<T>(Exception ex) where T : notnull
	{
		return default;
	}

	public static UniTask<T> FromResult<T>(T value) where T : notnull
	{
		return default;
	}

	public static UniTask FromCanceled(CancellationToken cancellationToken = default(CancellationToken))
	{
		return default;
	}

	public static UniTask<T?> FromCanceled<T>(CancellationToken cancellationToken = default(CancellationToken))
	{
		return default;
	}

	public static void Void(Func<UniTaskVoid> asyncAction)
	{
	}

	public static void Void(Func<CancellationToken, UniTaskVoid> asyncAction, CancellationToken cancellationToken)
	{
	}

	[AsyncStateMachine(typeof(_003CRunOnThreadPool_003Ed__98))]
	public static UniTask RunOnThreadPool(Action action, bool configureAwait = true, CancellationToken cancellationToken = default(CancellationToken))
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CRunOnThreadPool_003Ed__103<>))]
	public static UniTask<T?> RunOnThreadPool<T>(Func<UniTask<T>> func, bool configureAwait = true, CancellationToken cancellationToken = default(CancellationToken))
	{
		return default;
	}

	public static SwitchToMainThreadAwaitable SwitchToMainThread(CancellationToken cancellationToken = default(CancellationToken))
	{
		return default;
	}

	public static SwitchToThreadPoolAwaitable SwitchToThreadPool()
	{
		return default;
	}

	public static UniTask WaitUntil(Func<bool> predicate, PlayerLoopTiming timing = PlayerLoopTiming.Update, CancellationToken cancellationToken = default(CancellationToken), bool cancelImmediately = false)
	{
		return default;
	}

	public static UniTask WaitWhile(Func<bool> predicate, PlayerLoopTiming timing = PlayerLoopTiming.Update, CancellationToken cancellationToken = default(CancellationToken), bool cancelImmediately = false)
	{
		return default;
	}

	public static UniTask<T?[]?> WhenAll<T>(IEnumerable<UniTask<T>> tasks)
	{
		return default;
	}

	public static UniTask WhenAll(IEnumerable<UniTask> tasks)
	{
		return default;
	}

	public static UniTask<(T1, T2, T3)> WhenAll<T1, T2, T3>(UniTask<T1> task1, UniTask<T2> task2, UniTask<T3> task3)
	{
		return default;
	}

	public static UniTask<(int, T1, T2)> WhenAny<T1, T2>(UniTask<T1> task1, UniTask<T2> task2)
	{
		return default;
	}

	public static IUniTaskAsyncEnumerable<WhenEachResult<T?>>? WhenEach<T>(IEnumerable<UniTask<T>> tasks)
	{
		return null;
	}
}
[StructLayout((LayoutKind)3)]
[AsyncMethodBuilder(typeof(AsyncUniTaskMethodBuilder<>))]
public readonly struct UniTask<T> where T : notnull
{
	public readonly struct Awaiter(in UniTask<T> task) : ICriticalNotifyCompletion
	{
		private readonly UniTask<T> task = default;

		public bool IsCompleted
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			[DebuggerHidden]
			get
			{
				return false;
			}
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[DebuggerHidden]
		public T GetResult()
		{
			return default;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[DebuggerHidden]
		public void UnsafeOnCompleted(Action continuation)
		{
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[DebuggerHidden]
		public void SourceOnCompleted(Action<object> continuation, object state)
		{
		}
	}

	private readonly IUniTaskSource<T> source = null;

	private readonly T result = default;

	private readonly short token = 0;

	public UniTaskStatus Status
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		[DebuggerHidden]
		get
		{
			return UniTaskStatus.Pending;
		}
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[DebuggerHidden]
	public UniTask(T result)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[DebuggerHidden]
	public UniTask(IUniTaskSource<T> source, short token)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	[DebuggerHidden]
	public Awaiter GetAwaiter()
	{
		return default;
	}

	public UniTask AsUniTask()
	{
		return default;
	}

	public static implicit operator UniTask(UniTask<T> self)
	{
		return default;
	}

	public override string ToString()
	{
		return null;
	}
}
