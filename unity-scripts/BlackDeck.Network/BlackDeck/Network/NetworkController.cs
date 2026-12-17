using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using JetBrains.Annotations;

namespace BlackDeck.Network;

[UsedImplicitly]
public sealed class NetworkController : INetwork, IModuleInitialize, IModule, IModuleDestroy
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CRequestStart_003Ed__28<TRequest> : IAsyncStateMachine where TRequest : notnull, INetworkRequest
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<TRequest> _003C_003Et__builder;

		public TRequest request;

		public NetworkController _003C_003E4__this;

		public CancellationToken token;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CRequestStartNoQueue_003Ed__29<TRequest> : IAsyncStateMachine where TRequest : notnull, INetworkRequest
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<TRequest> _003C_003Et__builder;

		public TRequest request;

		public NetworkController _003C_003E4__this;

		public CancellationToken token;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CRequestsLoop_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NetworkController _003C_003E4__this;

		public CancellationToken token;

		public IFeatureApplication featureApplication;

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

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSendRequest_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NetworkController _003C_003E4__this;

		public CancellationToken cancellationToken;

		public INetworkRequest request;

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

	private static readonly ILogger Logger;

	private readonly List<INetworkRequest>? _queue;

	private bool _isFatalError;

	private int delayMilliseconds;

	[CompilerGenerated]
	private Action<NetworkEventType, IError> m_OnNetworkEvent;

	private INetworkRequest? _activeRequest;

	private float _realtimeActiveRequest;

	public int Order => 0;

	[NotNull]
	public NetworkBackendApi API { get; private set; }

	[NotNull]
	public NetworkBackendApi PlayFab { get; private set; }

	[NotNull]
	public NetworkBackendApi Nakama { get; private set; }

	public NetworkContext Context { get; private set; }

	public event Action<NetworkEventType, IError> OnNetworkEvent
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public void OnInitialize()
	{
	}

	public void SetContext(NetworkContext context)
	{
	}

	public void Setup()
	{
	}

	[AsyncStateMachine(typeof(_003CRequestStart_003Ed__28<>))]
	public UniTask<TRequest> RequestStart<TRequest>([NotNull] TRequest request, CancellationToken token) where TRequest : notnull, INetworkRequest
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CRequestStartNoQueue_003Ed__29<>))]
	public UniTask<TRequest> RequestStartNoQueue<TRequest>([NotNull] TRequest request, CancellationToken token) where TRequest : notnull, INetworkRequest
	{
		return default;
	}

	private bool ContainsRequest(INetworkRequest? request)
	{
		return false;
	}

	private bool WaitRequests()
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CRequestsLoop_003Ed__34))]
	private UniTask RequestsLoop(IFeatureApplication featureApplication, CancellationToken token)
	{
		return default;
	}

	private void ProcessErrors(INetworkRequest request)
	{
	}

	private void ControllerFatalError([NotNull] INetworkRequest initiator)
	{
	}

	[AsyncStateMachine(typeof(_003CSendRequest_003Ed__37))]
	private UniTask SendRequest(INetworkRequest request, CancellationToken cancellationToken)
	{
		return default;
	}

	public void OnDestroy()
	{
	}
}
