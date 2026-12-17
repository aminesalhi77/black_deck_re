using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using JetBrains.Annotations;

namespace BlackDeck.Features;

public abstract class FeatureLoadingTask : ILoadingTask
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass31_0
	{
		public FeatureLoadingTask _003C_003E4__this;

		public FeatureLoading loading;

		internal bool _003CTryExecute_003Eb__0()
		{
			return false;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CTryExecute_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureLoadingTask _003C_003E4__this;

		public FeatureLoading loading;

		public CancellationToken cancellationToken;

		private _003C_003Ec__DisplayClass31_0 _003C_003E8__1;

		private float _003Ctime_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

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

	private static readonly ILogger? Logger;

	[PublicAPI]
	public string Id { get; }

	[PublicAPI]
	public float TimeStart { get; private set; }

	[PublicAPI]
	public bool Executed { get; private set; }

	[PublicAPI]
	public bool Complete { get; private set; }

	[PublicAPI]
	public Exception? Exception { get; private set; }

	[PublicAPI]
	public float DurationWait { get; private set; }

	[PublicAPI]
	public float DurationExecute { get; private set; }

	protected FeatureLoadingTask(string id)
	{
	}

	protected virtual bool CanExecute(FeatureLoading loading)
	{
		return false;
	}

	protected virtual UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
	{
		return default;
	}

	[PublicAPI]
	[AsyncStateMachine(typeof(_003CTryExecute_003Ed__31))]
	public UniTask TryExecute(FeatureLoading loading, CancellationToken cancellationToken)
	{
		return default;
	}
}
