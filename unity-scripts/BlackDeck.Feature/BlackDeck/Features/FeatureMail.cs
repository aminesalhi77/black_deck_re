using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Data;
using BlackDeck.UI;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

public class FeatureMail : FeatureBase, IFeatureMail, IFeature
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass32_0
	{
		public HashSet<string> idsToDelete;

		internal void _003CReadNewMail_003Eb__0(NetworkMail m)
		{
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CClaimRewards_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IReadOnlyList<IDataModelItem>> _003C_003Et__builder;

		public IReadOnlyList<IDataModelLetter> letters;

		public CancellationToken token;

		public FeatureMail _003C_003E4__this;

		private ClaimRewardLettersRequest _003Crequest_003E5__2;

		private IReadOnlyList<IDataModelItem> _003Crewards_003E5__3;

		private UniTask<ClaimRewardLettersRequest>.Awaiter _003C_003Eu__1;

		private UniTask<bool>.Awaiter _003C_003Eu__2;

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
	private struct _003CCleanupBackendMail_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HashSet<string> ids;

		public CancellationToken token;

		private INetworkBackendMailApi _003CmailBackend_003E5__2;

		private int _003Climit_003E5__3;

		private int _003Cn_003E5__4;

		private UniTask<BlackDeck.Network.NetworkRequestBase2<NetworkResultEmpty>>.Awaiter _003C_003Eu__1;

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
	private struct _003CCreateLetterWithGems_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public string letterId;

		public int gems;

		public int coins;

		public string dynamicId;

		public string source;

		public FeatureMail _003C_003E4__this;

		private UniTask<CreateDynamicLetterRequest>.Awaiter _003C_003Eu__1;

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
	private struct _003CLoadBackendMail_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<List<NetworkMail>> _003C_003Et__builder;

		public CancellationToken token;

		private UniTask<BlackDeck.Network.NetworkRequestBase2<NetworkMailResponse>>.Awaiter _003C_003Eu__1;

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
	private struct _003CLoadMailConfig_003Ed__31 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureMail _003C_003E4__this;

		public CancellationToken token;

		public MailConfig mailConfig;

		public Version migrateVersion;

		private List<NetworkMail> _003CallBackendMail_003E5__2;

		private UniTask<List<NetworkMail>>.Awaiter _003C_003Eu__1;

		private UniTask<LoadMailConfigRequest>.Awaiter _003C_003Eu__2;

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
	private struct _003CReadNewMail_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureMail _003C_003E4__this;

		public CancellationToken token;

		private _003C_003Ec__DisplayClass32_0 _003C_003E8__1;

		public MailConfig mailConfig;

		private List<NetworkMail> _003CallBackendMail_003E5__2;

		private UniTask<List<NetworkMail>>.Awaiter _003C_003Eu__1;

		private UniTask<DataRequestArenaCheckMailDefense>.Awaiter _003C_003Eu__2;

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

	private const float CHECK_MAIL_DELAY = 60f;

	private DateTime _nextCheckMail;

	private IFeatureTimer _featureTimer;

	private IFeatureFragmentSummon _featureFragmentSummon;

	private IFeatureRewards _featureRewards;

	private IFeatureGuilds _featureGuilds;

	private IFeatureDecks _featureDecks;

	private IFeatureCardSkins _featureCardSkins;

	private DataFeatureMail _dataFeatureMail;

	private IBaseWindow _lastWindowBeforeLootOverflowToMail;

	private IDataEventLootOverflowToMail _eventLootOverflowToMail;

	private bool _isHoldEventLootOverflowToMail;

	[CompilerGenerated]
	private Action<IDataModelLetter> m_OnLetterChanged;

	[CompilerGenerated]
	private Action m_OnLettersChanged;

	public event Action<IDataModelLetter> OnLetterChanged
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

	public event Action OnLettersChanged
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

	private void InvokeOnLetterChanged(IEventBase eventBase)
	{
	}

	private void InvokeOnLettersChanged()
	{
	}

	public override void OnInitialized()
	{
	}

	public override void OnDispose()
	{
	}

	private void OnLootOverflowToMail(IEventBase eventBase)
	{
	}

	private void InvokeLootOverflowToMail(IDataEventLootOverflowToMail eventLootOverflowToMail)
	{
	}

	private void OnLootOverflow(IEventBase eventBase)
	{
	}

	[AsyncStateMachine(typeof(_003CLoadBackendMail_003Ed__25))]
	private UniTask<List<NetworkMail>> LoadBackendMail(CancellationToken token)
	{
		return default;
	}

	private List<MailLetterConfig> ParseMailboxMails(List<NetworkMail> allMail, MailConfig mailConfig)
	{
		return null;
	}

	public HashSet<string> BackendMailIdsOfDisabledMailTypes(MailConfig mailConfig, List<NetworkMail> allBackendMail)
	{
		return null;
	}

	public IEnumerable<NetworkMail> SelectSystemMessages(IEnumerable<NetworkMail> mails)
	{
		return null;
	}

	public HashSet<string> BackendMailIdsOfMailsDeletedFromMailbox(List<NetworkMail> allBackendMail)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CCleanupBackendMail_003Ed__30))]
	public UniTask CleanupBackendMail(HashSet<string> ids, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CLoadMailConfig_003Ed__31))]
	public UniTask LoadMailConfig(MailConfig mailConfig, Version migrateVersion, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CReadNewMail_003Ed__32))]
	public UniTask ReadNewMail(MailConfig mailConfig, CancellationToken token)
	{
		return default;
	}

	public IReadOnlyList<IDataModelLetter> GetLetters()
	{
		return null;
	}

	public void ShowPriorityLetters()
	{
	}

	public bool IsLetterValid(IDataModelLetter dataLetter, DateTime? time = null)
	{
		return false;
	}

	public string GetLetterTitle(IDataModelLetter dataLetter)
	{
		return null;
	}

	public string GetLetterText(IDataModelLetter dataLetter)
	{
		return null;
	}

	public string GetLetterButtonText(IDataModelLetter dataLetter)
	{
		return null;
	}

	public void Read(IDataModelLetter dataLetter)
	{
	}

	[AsyncStateMachine(typeof(_003CClaimRewards_003Ed__40))]
	public UniTask<IReadOnlyList<IDataModelItem>> ClaimRewards(IReadOnlyList<IDataModelLetter> letters, CancellationToken token)
	{
		return default;
	}

	public void DeleteAllRead()
	{
	}

	public bool SetHoldEventLootOverflowToMail(bool isHold)
	{
		return false;
	}

	public bool IsWaitReactLootOverflowToMail()
	{
		return false;
	}

	public int GetAlertCount()
	{
		return 0;
	}

	public void RemoveNewBadgeLetters()
	{
	}

	[AsyncStateMachine(typeof(_003CCreateLetterWithGems_003Ed__46))]
	public UniTask<bool> CreateLetterWithGems(int gems, int coins, string letterId, string dynamicId, string source)
	{
		return default;
	}

	public bool IsLetterLootValid(IReadOnlyList<IDataModelItem> letterLoot)
	{
		return false;
	}
}
