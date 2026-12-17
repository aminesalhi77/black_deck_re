using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Data;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

internal sealed class FeaturePlayer : FeatureBase, IFeaturePlayer, IFeature
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CTryCheckProfile_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public bool ignoreTimer;

		public FeaturePlayer _003C_003E4__this;

		public CancellationToken token;

		private UniTask<BlackDeck.Network.NetworkRequestBase2<NetworkResultProfileCheck>>.Awaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

		private UniTask<bool>.Awaiter _003C_003Eu__3;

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

	[CompilerGenerated]
	private Action<int> m_OnPlayerRankChanged;

	[CompilerGenerated]
	private Action<int> m_OnPlayerAvatarChanged;

	[CompilerGenerated]
	private Action m_OnPlayerAvatarAdded;

	[CompilerGenerated]
	private Action m_OnPlayerIsBannedChanged;

	private IFeatureApplication _featureApplication;

	private IFeatureConfigBundleLoader _featureConfigBundleLoader;

	private DataFeaturePlayer _dataFeaturePlayer;

	private DateTime _lastCheckProfile;

	private const float CHECK_PROFILE_DELAY = 60f;

	private bool _newRankAchieved;

	public List<string> ABSegmentsList { get; set; }

	public bool NewRankAchieved
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public int LastRank
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public bool IsArenaBan => false;

	public bool IsGuildsBan => false;

	public bool IsLiveopsBan => false;

	public event Action<int> OnPlayerRankChanged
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

	public event Action<int> OnPlayerAvatarChanged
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

	public event Action OnPlayerAvatarAdded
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

	public event Action OnPlayerIsBannedChanged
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

	public override void OnInitialized()
	{
	}

	public override void OnDispose()
	{
	}

	private void EventAvatarChangedHandler(IEventBase eventBase)
	{
	}

	private void EventAvatarAddedHandler(IEventBase eventBase)
	{
	}

	private void EventLevelUpHandler()
	{
	}

	private void EventPlayerBanStatusChangedHandler()
	{
	}

	[AsyncStateMachine(typeof(_003CTryCheckProfile_003Ed__40))]
	public UniTask<bool> TryCheckProfile(bool ignoreTimer, CancellationToken token)
	{
		return default;
	}

	public string GetUniqueId(bool temp)
	{
		return null;
	}

	public void SetSettings(NetworkPlayerSettings data)
	{
	}
}
