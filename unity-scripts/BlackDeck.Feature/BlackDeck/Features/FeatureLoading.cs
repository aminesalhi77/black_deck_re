using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Network;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using JetBrains.Annotations;

namespace BlackDeck.Features;

[UsedImplicitly]
public sealed class FeatureLoading : FeatureBase, IFeatureLoading, IFeature, ILoading
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CCopyFromPlayFab_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NetworkContext playFabContext;

		public NetworkContext nakamaContext;

		public CancellationToken cancellationToken;

		private NetworkRequestBase2<NetworkResultEmpty> _003CavatarSyncRequest_003E5__2;

		private UniTask<NetworkRequestBase2<NetworkResultProfileGet>>.Awaiter _003C_003Eu__1;

		private UniTask<NetworkRequestBase2<NetworkResultProfileSync>>.Awaiter _003C_003Eu__2;

		private UniTask<NetworkRequestBase2<NetworkResultEmpty>>.Awaiter _003C_003Eu__3;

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
	private struct _003CLoading_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureLoading _003C_003E4__this;

		public CancellationToken cancellationToken;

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
	private struct _003CPartialLoad_003Ed__34 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureLoading _003C_003E4__this;

		public Dictionary<string, string> remoteData;

		public CancellationToken token;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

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
	private struct _003CPartialLoadProfile_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public Dictionary<string, string> partialRemoteData;

		public CancellationToken token;

		private UniTask<PartialLoadProfileRequest>.Awaiter _003C_003Eu__1;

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

	public const string KeyBundles = "Bundles";

	public const string KeyAbGroup = "ABGroup";

	public const string KeyData = "Data";

	public const string KeySettings = "Settings";

	public const string KeyGuids = "Guilds";

	public const string KeyDecks = "Decks";

	public const string KeyIsCreated = "LoginResult";

	public const string KeyIsMissionTrigger = "MissionTrigger";

	public const string InAppProductsConfig = "InAppProductsConfig";

	public const string LoadBalancerSession = "LoadBalancerSession";

	private static readonly ILogger? Logger;

	private readonly Dictionary<string, object> _data;

	private readonly List<FeatureLoadingTask> _tasks;

	public static bool IsAlreadyStarted;

	private CancellationTokenSource? _cancellationTokenSourceLoad;

	public bool IsProvideLocalData { get; set; }

	public bool IsLoadingComplete { get; private set; }

	public IReadOnlyList<ILoadingTask> Tasks => null;

	public bool TaskComplete(string id)
	{
		return false;
	}

	public void SetData(string key, object data)
	{
	}

	public bool HasData(string key)
	{
		return false;
	}

	public T? GetData<T>(string key)
	{
		return default;
	}

	public void Banned()
	{
	}

	public override void OnInitialized()
	{
	}

	public override void OnDispose()
	{
	}

	private void Loading()
	{
	}

	[AsyncStateMachine(typeof(_003CLoading_003Ed__33))]
	public UniTask Loading(CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CPartialLoad_003Ed__34))]
	public UniTask PartialLoad(Dictionary<string, string> remoteData, CancellationToken token)
	{
		return default;
	}

	private static (Dictionary<string, Collection>, string) ParseFromRemote(IEnumerable<string> collectionsIds, Dictionary<string, string>? remoteData)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CCopyFromPlayFab_003Ed__36))]
	public UniTask CopyFromPlayFab(NetworkContext playFabContext, NetworkContext nakamaContext, CancellationToken cancellationToken)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CPartialLoadProfile_003Ed__37))]
	private UniTask<bool> PartialLoadProfile(Dictionary<string, string> partialRemoteData, CancellationToken token)
	{
		return default;
	}
}
