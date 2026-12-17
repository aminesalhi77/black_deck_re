using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Config;
using BlackDeck.Network;
using Core5;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine.Networking;

namespace BlackDeck.Features;

public class FeatureLoadingTaskConfigsProtoLoad : FeatureLoadingTask
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass6_0
	{
		public FeatureLoadingTaskConfigsProtoLoad _003C_003E4__this;

		public NetworkConfigInfo networkInfo;

		public EntityPack entityPack;

		internal void _003CLoadFromServer_003Eb__0()
		{
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CExecute_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken cancellationToken;

		public FeatureLoadingTaskConfigsProtoLoad _003C_003E4__this;

		private NetworkRequestBase2<NetworkResultCdnConfig> _003Crequest_003E5__2;

		private UniTask<NetworkRequestBase2<NetworkResultCdnConfig>>.Awaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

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
	private struct _003CLoadConfig_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ICollection<NetworkConfigInfo> networkConfigInfos;

		public FeatureLoadingTaskConfigsProtoLoad _003C_003E4__this;

		public CancellationToken cancellationToken;

		private EntityPack _003CrootEntityPack_003E5__2;

		private IUniTaskAsyncEnumerator<Cysharp.Threading.Tasks.WhenEachResult<EntityPack>> _003C_003E7__wrap2;

		private object _003C_003E7__wrap3;

		private int _003C_003E7__wrap4;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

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
	private struct _003CLoadFromCache_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<EntityPack> _003C_003Et__builder;

		public FeatureLoadingTaskConfigsProtoLoad _003C_003E4__this;

		public NetworkConfigInfo networkInfo;

		private SwitchToMainThreadAwaitable.Awaiter _003C_003Eu__1;

		private UniTask<EntityPack>.Awaiter _003C_003Eu__2;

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
	private struct _003CLoadFromServer_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<EntityPack> _003C_003Et__builder;

		public FeatureLoadingTaskConfigsProtoLoad _003C_003E4__this;

		public NetworkConfigInfo networkInfo;

		private _003C_003Ec__DisplayClass6_0 _003C_003E8__1;

		private UnityWebRequest _003Crequest_003E5__2;

		private UnityAsyncExtensions.UnityWebRequestAsyncOperationAwaiter _003C_003Eu__1;

		private MemoryStream _003Cstream_003E5__3;

		private SwitchToThreadPoolAwaitable.Awaiter _003C_003Eu__2;

		private SwitchToMainThreadAwaitable.Awaiter _003C_003Eu__3;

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

	private ConfigCache _configCache;

	public FeatureLoadingTaskConfigsProtoLoad()
		: base(null)
	{
	}

	protected override bool CanExecute(FeatureLoading loading)
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CExecute_003Ed__3))]
	protected override UniTask Execute(FeatureLoading loading, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CLoadConfig_003Ed__4))]
	private UniTask LoadConfig(ICollection<NetworkConfigInfo> networkConfigInfos, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CLoadFromCache_003Ed__5))]
	private UniTask<EntityPack> LoadFromCache(NetworkConfigInfo networkInfo)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CLoadFromServer_003Ed__6))]
	private UniTask<EntityPack> LoadFromServer(NetworkConfigInfo networkInfo)
	{
		return default;
	}

	private void SavePackToCache(EntityPack entityPack, NetworkConfigInfo networkInfo)
	{
	}
}
