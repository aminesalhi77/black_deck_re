using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

[assembly: AssemblyVersion("0.0.0.0")]
namespace Microsoft.CodeAnalysis
{
	internal sealed class EmbeddedAttribute : Attribute
	{
		public EmbeddedAttribute()
		{
			throw null;
		}
	}
}
namespace System.Runtime.CompilerServices
{
	internal sealed class NullableAttribute : Attribute
	{
		public readonly byte[] NullableFlags;

		public NullableAttribute(byte P_0)
		{
			throw null;
		}

		public NullableAttribute(byte[] P_0)
		{
			throw null;
		}
	}
	internal sealed class NullableContextAttribute : Attribute
	{
		public readonly byte Flag;

		public NullableContextAttribute(byte P_0)
		{
			throw null;
		}
	}
}
internal class UnitySourceGeneratedAssemblyMonoScriptTypes_v1
{
	private struct MonoScriptData
	{
		public byte[] FilePathsData;

		public byte[] TypesData;

		public int TotalTypes;

		public int TotalFiles;

		public bool IsEditorOnly;
	}

	[MethodImpl((MethodImplOptions)256)]
	private static MonoScriptData Get()
	{
		throw null;
	}

	public UnitySourceGeneratedAssemblyMonoScriptTypes_v1()
	{
		throw null;
	}
}
namespace BlackDeck.Network
{
	public sealed class NetworkController : INetwork, IModuleInitialize, IModule, IModuleDestroy
	{
		[StructLayout((LayoutKind)3)]
		private struct <RequestStart>d__28<TRequest> : IAsyncStateMachine where TRequest : INetworkRequest
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<TRequest> <>t__builder;

			public TRequest request;

			public NetworkController <>4__this;

			public CancellationToken token;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <RequestStartNoQueue>d__29<TRequest> : IAsyncStateMachine where TRequest : INetworkRequest
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder<TRequest> <>t__builder;

			public TRequest request;

			public NetworkController <>4__this;

			public CancellationToken token;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <RequestsLoop>d__34 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public NetworkController <>4__this;

			public CancellationToken token;

			public IFeatureApplication featureApplication;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[StructLayout((LayoutKind)3)]
		private struct <SendRequest>d__37 : IAsyncStateMachine
		{
			public int <>1__state;

			public AsyncUniTaskMethodBuilder <>t__builder;

			public NetworkController <>4__this;

			public CancellationToken cancellationToken;

			public INetworkRequest request;

			private UniTask.Awaiter <>u__1;

			private void MoveNext()
			{
				throw null;
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			private void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				throw null;
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		private static readonly ILogger Logger;

		private readonly List<INetworkRequest> _queue;

		private bool _isFatalError;

		private int delayMilliseconds;

		private Action<NetworkEventType, IError> m_OnNetworkEvent;

		private INetworkRequest _activeRequest;

		private float _realtimeActiveRequest;

		public int Order
		{
			get
			{
				throw null;
			}
		}

		public NetworkBackendApi API
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public NetworkBackendApi PlayFab
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public NetworkBackendApi Nakama
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public NetworkContext Context
		{
			get
			{
				throw null;
			}
			private set
			{
				throw null;
			}
		}

		public event Action<NetworkEventType, IError> OnNetworkEvent
		{
			add
			{
				throw null;
			}
			remove
			{
				throw null;
			}
		}

		public void OnInitialize()
		{
			throw null;
		}

		public void SetContext(NetworkContext context)
		{
			throw null;
		}

		public void Setup()
		{
			throw null;
		}

		public UniTask<TRequest> RequestStart<TRequest>(TRequest request, CancellationToken token) where TRequest : INetworkRequest
		{
			throw null;
		}

		public UniTask<TRequest> RequestStartNoQueue<TRequest>(TRequest request, CancellationToken token) where TRequest : INetworkRequest
		{
			throw null;
		}

		private bool ContainsRequest(INetworkRequest request)
		{
			throw null;
		}

		private bool WaitRequests()
		{
			throw null;
		}

		private UniTask RequestsLoop(IFeatureApplication featureApplication, CancellationToken token)
		{
			throw null;
		}

		private void ProcessErrors(INetworkRequest request)
		{
			throw null;
		}

		private void ControllerFatalError(INetworkRequest initiator)
		{
			throw null;
		}

		private UniTask SendRequest(INetworkRequest request, CancellationToken cancellationToken)
		{
			throw null;
		}

		public void OnDestroy()
		{
			throw null;
		}

		public NetworkController()
		{
			throw null;
		}

		static NetworkController()
		{
			throw null;
		}

		private bool <SendRequest>b__37_0()
		{
			throw null;
		}
	}
}
