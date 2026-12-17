using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Data;
using BlackDeck.Network;
using BlackDeck.UI;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using JetBrains.Annotations;

namespace BlackDeck.Features;

[UsedImplicitly]
public class FeatureGuilds : FeatureBase, IFeatureGuilds, IFeature, IFeatureUpdate
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass112_0
	{
		public FeatureGuilds _003C_003E4__this;

		public Action callBack;

		public bool isLoadPanel;

		public bool isOpenPopUps;

		public Func<bool, IBaseWindow> actionNotGuild;

		public Func<bool, IBaseWindow> _003C_003E9__1;

		internal IBaseWindow _003COpenGuildsAsync_003Eb__0(bool isLoadProcess)
		{
			return null;
		}

		internal IBaseWindow _003COpenGuildsAsync_003Eb__1(bool isChange)
		{
			return null;
		}

		internal IBaseWindow _003COpenGuildsAsync_003Eb__3(bool isChange)
		{
			return null;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass132_0
	{
		public FeatureGuilds _003C_003E4__this;

		public string helpId;

		internal bool _003CGuildRequestFragmentSendHelp_003Eb__0()
		{
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass175_0
	{
		public IDataModelArenaPlayer arenaPlayer;

		internal bool _003CLoadArenaPlayerInfo_003Eb__0(IDataModelArenaPlayer e)
		{
			return false;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass176_0
	{
		public NetworkGuildWarChampion champion;

		internal bool _003CLoadArenaPlayerInfo_003Eb__0(IDataModelArenaPlayer e)
		{
			return false;
		}
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CAutoJoin_003Ed__110 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureGuilds _003C_003E4__this;

		private UniTask<NetworkGuildInfo>.Awaiter _003C_003Eu__1;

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
	private struct _003CClearGuildData_003Ed__173 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureGuilds _003C_003E4__this;

		public CancellationToken token;

		private UniTask<DataRequestGuildLeave>.Awaiter _003C_003Eu__1;

		private UniTask<DataRequestGuildChatClear>.Awaiter _003C_003Eu__2;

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
	private struct _003CGetGuildInfo_003Ed__120 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<NetworkGuildInfo> _003C_003Et__builder;

		public FeatureGuilds _003C_003E4__this;

		public CancellationToken token;

		private UniTask<NetworkRequestBase2<NetworkResultGuildInfo>>.Awaiter _003C_003Eu__1;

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
	private struct _003CGuildAnnouncementUpdate_003Ed__126 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FeatureGuilds _003C_003E4__this;

		public string message;

		public CancellationToken token;

		private UniTask<NetworkRequestBase2<NetworkResultEmpty>>.Awaiter _003C_003Eu__1;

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
	private struct _003CGuildAutoJoin_003Ed__121 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<NetworkGuildInfo> _003C_003Et__builder;

		public FeatureGuilds _003C_003E4__this;

		public string language;

		public CancellationToken token;

		public bool guildPopup;

		private NetworkRequestBase2<NetworkResultGuildAutoJoin> _003CrequestGuildJoinRequest_003E5__2;

		private UniTask<NetworkRequestBase2<NetworkResultGuildAutoJoin>>.Awaiter _003C_003Eu__1;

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
	private struct _003CGuildJoinAccept_003Ed__123 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureGuilds _003C_003E4__this;

		public string userId;

		public string messageId;

		public CancellationToken token;

		private UniTask<NetworkRequestBase2<NetworkResultEmpty>>.Awaiter _003C_003Eu__1;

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
	private struct _003CGuildJoinReject_003Ed__124 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureGuilds _003C_003E4__this;

		public string userId;

		public string messageId;

		public CancellationToken token;

		private UniTask<NetworkRequestBase2<NetworkResultEmpty>>.Awaiter _003C_003Eu__1;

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
	private struct _003CGuildJoinRequest_003Ed__122 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureGuilds _003C_003E4__this;

		public string guildId;

		public string requestMessage;

		public CancellationToken token;

		private NetworkRequestBase2<NetworkResultGuildJoin> _003CrequestGuildJoinRequest_003E5__2;

		private UniTask<NetworkRequestBase2<NetworkResultGuildJoin>>.Awaiter _003C_003Eu__1;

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
	private struct _003CGuildLeave_003Ed__129 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FeatureGuilds _003C_003E4__this;

		public CancellationToken token;

		private string _003CguildId_003E5__2;

		private GuildRole _003Crole_003E5__3;

		private NetworkRequestBase2<NetworkResultGuildInfo> _003CrequestGuildLeave_003E5__4;

		private UniTask<NetworkRequestBase2<NetworkResultGuildInfo>>.Awaiter _003C_003Eu__1;

		private UniTask<DataRequestGuildLeave>.Awaiter _003C_003Eu__2;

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
	private struct _003CGuildNextLeaderInfo_003Ed__130 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<NetworkUserInfo> _003C_003Et__builder;

		public FeatureGuilds _003C_003E4__this;

		public CancellationToken token;

		private UniTask<NetworkRequestBase2<NetworkResultUserInfo>>.Awaiter _003C_003Eu__1;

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
	private struct _003CGuildRequestFragmentSendHelp_003Ed__132 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureGuilds _003C_003E4__this;

		public IChatMessageFragmentsRequest message;

		public CancellationToken token;

		public int count;

		public int chapterIndex;

		private _003C_003Ec__DisplayClass132_0 _003C_003E8__1;

		private string _003CcardId_003E5__2;

		private string _003CtargetUserId_003E5__3;

		private string _003CmessageId_003E5__4;

		private int _003CleftCount_003E5__5;

		private SourceData _003Csource_003E5__6;

		private UniTask.Awaiter _003C_003Eu__1;

		private int _003CaddExp_003E5__7;

		private NetworkRequestBase2<NetworkResultFragmentsSendHelp> _003CrequestGuildFragmentSendHelp_003E5__8;

		private UniTask<NetworkRequestBase2<NetworkResultFragmentsSendHelp>>.Awaiter _003C_003Eu__2;

		private UniTask<DataRequestGuildFragmentsSend>.Awaiter _003C_003Eu__3;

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
	private struct _003CGuildRequestFragmentsHelp_003Ed__131 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureGuilds _003C_003E4__this;

		public int maxFragmentsCount;

		public string cardId;

		public CancellationToken token;

		private NetworkRequestBase2<NetworkResultFragmentsHelp> _003CrequestGuildFragmentHelp_003E5__2;

		private UniTask<NetworkRequestBase2<NetworkResultFragmentsHelp>>.Awaiter _003C_003Eu__1;

		private UniTask<DataRequestGuildFragmentsHelp>.Awaiter _003C_003Eu__2;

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
	private struct _003CGuildRequestFragmentsHelpSpeedUp_003Ed__134 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureGuilds _003C_003E4__this;

		public string messageId;

		public CancellationToken token;

		private UniTask<NetworkRequestBase2<NetworkResultRemoveFragmentsHelp>>.Awaiter _003C_003Eu__1;

		private UniTask<DataRequestGuildFragmentsHelpSpeedUp>.Awaiter _003C_003Eu__2;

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
	private struct _003CGuildSearch_003Ed__118 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<(bool resetOpen, bool resetLangTag)> _003C_003Et__builder;

		public FeatureGuilds _003C_003E4__this;

		public string nameFilter;

		public bool? isOpen;

		public string language;

		public CancellationToken token;

		private NetworkRequestBase2<NetworkResultGuildSearch> _003Crequest_003E5__2;

		private UniTask<NetworkRequestBase2<NetworkResultGuildSearch>>.Awaiter _003C_003Eu__1;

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
	private struct _003CGuildSearchNext_003Ed__119 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureGuilds _003C_003E4__this;

		public CancellationToken token;

		private UniTask<NetworkRequestBase2<NetworkResultGuildSearch>>.Awaiter _003C_003Eu__1;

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
	private struct _003CGuildUserDemote_003Ed__128 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FeatureGuilds _003C_003E4__this;

		public string userId;

		public bool clearMessages;

		public CancellationToken token;

		private GuildRole _003CroleOld_003E5__2;

		private UniTask<NetworkRequestBase2<NetworkResultEmpty>>.Awaiter _003C_003Eu__1;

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
	private struct _003CGuildUserPromote_003Ed__127 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FeatureGuilds _003C_003E4__this;

		public string userId;

		public CancellationToken token;

		private GuildRole _003CroleOld_003E5__2;

		private UniTask<NetworkRequestBase2<NetworkResultEmpty>>.Awaiter _003C_003Eu__1;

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
	private struct _003CJoinGuildInfoAsync_003Ed__190 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public NetworkGuildInfo guildInfo;

		public CancellationToken token;

		public FeatureGuilds _003C_003E4__this;

		private UniTask<DataRequestGuildJoin>.Awaiter _003C_003Eu__1;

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
	private struct _003CKickedAsync_003Ed__174 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureGuilds _003C_003E4__this;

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
	private struct _003CLoadArenaPlayerInfo_003Ed__175 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<(IDataModelArenaPlayer, NetworkGuildInfo)> _003C_003Et__builder;

		public IDataModelArenaPlayer arenaPlayer;

		public bool isShowPreloader;

		public CancellationToken token;

		private _003C_003Ec__DisplayClass175_0 _003C_003E8__1;

		public FeatureGuilds _003C_003E4__this;

		public NetworkGuildInfo guildInfo;

		private UniTask<NetworkRequestBase2<NetworkResultArenaInfo>>.Awaiter _003C_003Eu__1;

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
	private struct _003CLoadArenaPlayerInfo_003Ed__176 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<(IDataModelArenaPlayer, NetworkGuildInfo)> _003C_003Et__builder;

		public NetworkGuildWarChampion champion;

		public bool isShowPreloader;

		public bool attackDeck;

		public CancellationToken token;

		private _003C_003Ec__DisplayClass176_0 _003C_003E8__1;

		public FeatureGuilds _003C_003E4__this;

		public NetworkGuildInfo guildInfo;

		private List<string> _003Cdecks_003E5__2;

		private UniTask<NetworkRequestBase2<NetworkResultArenaInfo>>.Awaiter _003C_003Eu__1;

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
	private struct _003CLoadGuildInfo_003Ed__177 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureGuilds _003C_003E4__this;

		public bool isShowPreloader;

		public string guildId;

		public bool isDisableSendWars;

		public CancellationToken token;

		private UniTask<NetworkRequestBase2<NetworkResultGuildInfo>>.Awaiter _003C_003Eu__1;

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
	private struct _003COpenChampionInfoAsync_003Ed__117 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool attackDeck;

		public FeatureGuilds _003C_003E4__this;

		public NetworkGuildWarChampion champion;

		public int deckIndex;

		public bool forceSelectButtonsState;

		public CancellationToken token;

		private ChampionInfoPopUp _003CchampionInfoPopUp_003E5__2;

		private Dictionary<string, (IDataModelArenaPlayer, NetworkGuildInfo)> _003Ccache_003E5__3;

		private (IDataModelArenaPlayer, NetworkGuildInfo) _003CplayerPair_003E5__4;

		private UniTask<(IDataModelArenaPlayer, NetworkGuildInfo)>.Awaiter _003C_003Eu__1;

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
	private struct _003COpenGuildsAsync_003Ed__112 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureGuilds _003C_003E4__this;

		public Action callBack;

		public bool isLoadPanel;

		public bool isOpenPopUps;

		public CancellationToken token;

		private _003C_003Ec__DisplayClass112_0 _003C_003E8__1;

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
	private struct _003COpenPlayerInfoAsync_003Ed__115 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IDataModelArenaPlayer arenaPlayer;

		public FeatureGuilds _003C_003E4__this;

		public NetworkGuildInfo guildInfo;

		public CancellationToken token;

		public bool isPlayerInfoUpdated;

		public bool attackDeck;

		public IDataModelArenaLog log;

		private IDataModelArenaPlayer _003CarenaPlayerOrigin_003E5__2;

		private UniTask<(IDataModelArenaPlayer, NetworkGuildInfo)>.Awaiter _003C_003Eu__1;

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
	private struct _003CRequestGuildAddExpAsync_003Ed__162 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FeatureGuilds _003C_003E4__this;

		public int addExp;

		public CancellationToken token;

		public SourceData source;

		private UniTask<NetworkRequestBase2<NetworkResultEmpty>>.Awaiter _003C_003Eu__1;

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
	private struct _003CRequestGuildBuyShopItem_003Ed__156 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IReadOnlyList<IDataModelItem>> _003C_003Et__builder;

		public IConfigGuildShopSlot configGuildShopSlot;

		public int buyCount;

		public CancellationToken token;

		public FeatureGuilds _003C_003E4__this;

		private DataRequestGuildBuyShopItem _003Crequest_003E5__2;

		private UniTask<DataRequestGuildBuyShopItem>.Awaiter _003C_003Eu__1;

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
	private struct _003CRequestGuildCreate_003Ed__135 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<(NetworkGuildInfo, GuildJoinType)> _003C_003Et__builder;

		public FeatureGuilds _003C_003E4__this;

		public string name;

		public string description;

		public string avatarUrl;

		public bool isOpen;

		public int minRank;

		public string language;

		public CancellationToken token;

		private GuildJoinType _003CguildJoinType_003E5__2;

		private NetworkRequestBase2<NetworkResultGuildCreate> _003CrequestGuildCreate_003E5__3;

		private UniTask<NetworkRequestBase2<NetworkResultGuildCreate>>.Awaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

		private UniTask<DataRequestGuildCreate>.Awaiter _003C_003Eu__3;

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
	private struct _003CRequestGuildEdit_003Ed__125 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public FeatureGuilds _003C_003E4__this;

		public string name;

		public string description;

		public string avatarUrl;

		public bool isOpen;

		public int minRank;

		public string language;

		public int maxCount;

		public CancellationToken token;

		private string _003ColdName_003E5__2;

		private string _003ColdDescription_003E5__3;

		private string _003ColdAvatarUrl_003E5__4;

		private bool _003ColdIntroType_003E5__5;

		private string _003ColdLanguage_003E5__6;

		private int _003ColdMinRank_003E5__7;

		private UniTask<NetworkRequestBase2<NetworkResultEmpty>>.Awaiter _003C_003Eu__1;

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
	private struct _003CSetGuildInfoAsync_003Ed__172 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public FeatureGuilds _003C_003E4__this;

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
	private struct _003CTimeOutRemoveFragmentsHelp_003Ed__187 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureGuilds _003C_003E4__this;

		public CancellationToken token;

		private UniTask<NetworkRequestBase2<NetworkResultRemoveFragmentsHelp>>.Awaiter _003C_003Eu__1;

		private UniTask<DataRequestGuildFragmentsHelpClear>.Awaiter _003C_003Eu__2;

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
	private Action<NetworkGuildInfo> m_OnGuildChanged;

	[CompilerGenerated]
	private Action<IDataModelArenaPlayer> m_OnArenaPlayerChanged;

	[CompilerGenerated]
	private Action m_OnJoinLeaveGuild;

	[CompilerGenerated]
	private Action<string> m_OnGuildRemoved;

	[CompilerGenerated]
	private Action<NetworkGuildInfo> m_OnGuildJoin;

	[CompilerGenerated]
	private Action m_OnGuildLeave;

	[CompilerGenerated]
	private Action m_OnSearchGuildsChanged;

	[CompilerGenerated]
	private Action<bool> m_OnRoleChanged;

	[CompilerGenerated]
	private Action m_OnGuildChatOpened;

	[CompilerGenerated]
	private Action m_OnGuildChatClosed;

	[CompilerGenerated]
	private Action<string> m_OnAnnouncementChanged;

	[CompilerGenerated]
	private Action<string> m_OnGuildArenaPlayerLeave;

	[CompilerGenerated]
	private Action m_OnGuildBossesChanged;

	[CompilerGenerated]
	private Action m_OnGuildInfoUpdated;

	[CompilerGenerated]
	private Action m_OnGuildWarsChanged;

	[CompilerGenerated]
	private Action m_OnFragmentRequestQueueChanged;

	private NetworkGuildBosses _guildBosses;

	private NetworkGuildWars _guildWars;

	private bool _isAnySetGuildInfo;

	private INetworkBackendGuildsApi _backendGuildsApi;

	private FeatureGuildChat _featureGuildChat;

	private IFeatureArena _featureArena;

	private IFeatureTimer _featureTimer;

	private IFeatureMissions _featureMissions;

	private IFeatureGuildBoss _featureGuildBoss;

	private IFeatureGods _featureGods;

	private IFeatureBattle _featureBattle;

	private IFeaturePlayer _featurePlayer;

	private IFeatureTutorial _featureTutorial;

	private IFeatureGuildWar _featureGuildWar;

	private DataFeatureGuilds _dataFeatureGuilds;

	private DataFeatureGuildShop _dataFeatureGuildShop;

	private DataFeatureRank _dataFeatureRank;

	private readonly List<NetworkGuildInfo> _searchGuilds;

	private string _searchGuildsNextCursor;

	private string _searchGuildsNameFilter;

	private bool? _searchGuildsIsOpen;

	private string _searchGuildsLanguage;

	private bool _isDirtySearchGuilds;

	private string _currentWarId;

	private readonly Queue<INetworkEventReceivedChannelMessage> _eventReceivedChannelMessages;

	private readonly Dictionary<string, (IDataModelArenaPlayer, NetworkGuildInfo)> _dataPlayersCache;

	private readonly Dictionary<string, Dictionary<string, (IDataModelArenaPlayer, NetworkGuildInfo)>> _championsAttackCache;

	private readonly Dictionary<string, Dictionary<string, (IDataModelArenaPlayer, NetworkGuildInfo)>> _championsDefendCache;

	private readonly Queue<string> _fragmentRequestQueue;

	public NetworkGuildInfo? GuildInfo => null;

	public NetworkGuildBosses GuildBosses => null;

	public NetworkGuildWars GuildWars => null;

	public string GuildShard => null;

	public string GuildId => null;

	public GuildRole GuildRole => GuildRole.Leader;

	public IReadOnlyList<NetworkGuildInfo> SearchGuilds => null;

	public int ActiveGuildJoinRequestCount { get; private set; }

	public int ActiveGuildBansCount { get; private set; }

	public event Action<NetworkGuildInfo> OnGuildChanged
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

	public event Action<IDataModelArenaPlayer> OnArenaPlayerChanged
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

	public event Action OnJoinLeaveGuild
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

	public event Action<string> OnGuildRemoved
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

	public event Action<NetworkGuildInfo> OnGuildJoin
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

	public event Action OnGuildLeave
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

	public event Action OnSearchGuildsChanged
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

	public event Action<bool> OnRoleChanged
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

	public event Action OnGuildChatOpened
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

	public event Action OnGuildChatClosed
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

	public event Action<string> OnAnnouncementChanged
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

	public event Action<string> OnGuildArenaPlayerLeave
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

	public event Action OnGuildBossesChanged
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

	public event Action OnGuildInfoUpdated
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

	public event Action OnGuildWarsChanged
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

	public event Action OnFragmentRequestQueueChanged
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

	public void SetActiveGuildJoinRequestCount(int activeGuildApplicationsCount)
	{
	}

	public void SetActiveGuildBansCount(int activeGuildBansCount)
	{
	}

	public void SetGuildInfo(NetworkGuildInfo guildInfo, GuildChangeStatsType type = GuildChangeStatsType.None)
	{
	}

	public IReadOnlyList<IDataModelItem> GetShopSlotLootById(string slotId, IGameRandom random = null)
	{
		return null;
	}

	public void UpdateShopSlotLoot(string slotId, IGameRandom random = null)
	{
	}

	public void JoinGuildInfo(NetworkGuildInfo guildInfo)
	{
	}

	public string GetSearchGuildsNextCursor()
	{
		return null;
	}

	public bool IsNextLeader()
	{
		return false;
	}

	public bool IsSupportGuilds()
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CAutoJoin_003Ed__110))]
	public UniTask AutoJoin()
	{
		return default;
	}

	public void OpenGuilds(bool isLoadPanel = false, bool isOpenPopUps = true, Action callBack = null)
	{
	}

	[AsyncStateMachine(typeof(_003COpenGuildsAsync_003Ed__112))]
	private UniTask OpenGuildsAsync(bool isLoadPanel, bool isOpenPopUps, Action callBack, CancellationToken token)
	{
		return default;
	}

	public void OpenGuild(NetworkGuildInfo guildInfo, bool isShowPreloader = false, bool isDisableSendWars = false)
	{
	}

	public void OpenPlayerInfo(IDataModelArenaPlayer arenaPlayer, NetworkGuildInfo guildInfo, bool attackDeck = false, bool isPlayerInfoUpdated = true, IDataModelArenaLog? log = null)
	{
	}

	[AsyncStateMachine(typeof(_003COpenPlayerInfoAsync_003Ed__115))]
	private UniTask OpenPlayerInfoAsync(IDataModelArenaPlayer arenaPlayer, NetworkGuildInfo guildInfo, bool attackDeck, bool isPlayerInfoUpdated, IDataModelArenaLog? log, CancellationToken token)
	{
		return default;
	}

	public void OpenChampionInfo(NetworkGuildWarChampion champion, bool attackDeck = false, int deckIndex = -1, bool forceSelectButtonsState = false)
	{
	}

	[AsyncStateMachine(typeof(_003COpenChampionInfoAsync_003Ed__117))]
	private UniTask OpenChampionInfoAsync(NetworkGuildWarChampion champion, bool attackDeck, int deckIndex, bool forceSelectButtonsState, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CGuildSearch_003Ed__118))]
	public UniTask<(bool, bool)> GuildSearch(string nameFilter, bool? isOpen, string language, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CGuildSearchNext_003Ed__119))]
	public UniTask GuildSearchNext(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CGetGuildInfo_003Ed__120))]
	public UniTask<NetworkGuildInfo> GetGuildInfo(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CGuildAutoJoin_003Ed__121))]
	public UniTask<NetworkGuildInfo> GuildAutoJoin(string language, bool guildPopup, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CGuildJoinRequest_003Ed__122))]
	public UniTask GuildJoinRequest(string guildId, string requestMessage, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CGuildJoinAccept_003Ed__123))]
	public UniTask GuildJoinAccept(string userId, string messageId, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CGuildJoinReject_003Ed__124))]
	public UniTask GuildJoinReject(string userId, string messageId, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CRequestGuildEdit_003Ed__125))]
	public UniTask<bool> RequestGuildEdit(string name, string description, string avatarUrl, bool isOpen, int minRank, string language, int maxCount, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CGuildAnnouncementUpdate_003Ed__126))]
	public UniTask<bool> GuildAnnouncementUpdate(string message, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CGuildUserPromote_003Ed__127))]
	public UniTask<bool> GuildUserPromote(string userId, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CGuildUserDemote_003Ed__128))]
	public UniTask<bool> GuildUserDemote(string userId, bool clearMessages, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CGuildLeave_003Ed__129))]
	public UniTask<bool> GuildLeave(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CGuildNextLeaderInfo_003Ed__130))]
	public UniTask<NetworkUserInfo> GuildNextLeaderInfo(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CGuildRequestFragmentsHelp_003Ed__131))]
	public UniTask GuildRequestFragmentsHelp(int maxFragmentsCount, string cardId, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CGuildRequestFragmentSendHelp_003Ed__132))]
	public UniTask GuildRequestFragmentSendHelp(IChatMessageFragmentsRequest message, int count, int chapterIndex, CancellationToken token)
	{
		return default;
	}

	public bool IsQueueGuildRequestFragmentSendHelp(string helpId)
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CGuildRequestFragmentsHelpSpeedUp_003Ed__134))]
	public UniTask GuildRequestFragmentsHelpSpeedUp(string messageId, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CRequestGuildCreate_003Ed__135))]
	public UniTask<(NetworkGuildInfo, GuildJoinType)> RequestGuildCreate(string name, string description, string avatarUrl, bool isOpen, int minRank, string language, CancellationToken token)
	{
		return default;
	}

	public bool CheckCreateGuild()
	{
		return false;
	}

	public bool IsHaveGuild()
	{
		return false;
	}

	public bool IsMyGuild(string guildId)
	{
		return false;
	}

	public bool IsUserGuild(NetworkGuildInfo guildInfo, string userId)
	{
		return false;
	}

	public bool CheckRoleAction(ConfigEnums.GuildRoleAction roleAction)
	{
		return false;
	}

	public NetworkUserInfo GetUserInfo(string userId)
	{
		return null;
	}

	public TimeSpan GetFragmentsHelpRequestCooldownTime()
	{
		return default;
	}

	public string GetLegendarySundayLeftTime()
	{
		return null;
	}

	public bool CanSendAnnouncement(out TimeSpan leftTime)
	{
		leftTime = default;
		return false;
	}

	public bool CanSendFragmentsHelpRequest()
	{
		return false;
	}

	public int GetAlerts()
	{
		return 0;
	}

	public int GetGuildChatAlerts()
	{
		return 0;
	}

	public int? GetGuildLevel()
	{
		return null;
	}

	public int? GetCurrentGuildExp()
	{
		return null;
	}

	public bool IsRoleChanged(out bool isPromoted)
	{
		isPromoted = default;
		return false;
	}

	public void SaveRoleInPlayer()
	{
	}

	public bool IsNeedShowJoinedPopUp()
	{
		return false;
	}

	public bool IsNeedShowKickedPopUp()
	{
		return false;
	}

	public void JoinedPopUpShowed()
	{
	}

	public void KickedPopUpShowed()
	{
	}

	[AsyncStateMachine(typeof(_003CRequestGuildBuyShopItem_003Ed__156))]
	public UniTask<IReadOnlyList<IDataModelItem>> RequestGuildBuyShopItem(IConfigGuildShopSlot configGuildShopSlot, int buyCount, CancellationToken token)
	{
		return default;
	}

	public void InvokeOnGuildChatClosed()
	{
	}

	public bool IsGuildShopTimerSlotLocked(IConfigGuildShopSlot slotConfig)
	{
		return false;
	}

	public string GetGuildShopSlotTimerString(IConfigGuildShopSlot slotConfig)
	{
		return null;
	}

	public string GetGuildShopResetTimeString()
	{
		return null;
	}

	public string GetGuildQuestsResetTimeString()
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CRequestGuildAddExpAsync_003Ed__162))]
	public UniTask<bool> RequestGuildAddExpAsync(int addExp, SourceData source, CancellationToken token)
	{
		return default;
	}

	public void UpdateUserDamage(ConfigEnums.GuildBossType bossType, ConfigEnums.GuildBossDifficulty difficulty, long userDamage, int revision)
	{
	}

	public void OnUpdate(float deltaTime)
	{
	}

	private void UpdateInfoGuildBosses(NetworkGuildBosses guildBosses)
	{
	}

	private void UpdateChampionStatusInvoke(IEnumerable<NetworkGuildWarChampion> guildWarChampions)
	{
	}

	private void UpdateGuildWarInfos(IReadOnlyList<NetworkGuildWarInfo> guildWarInfos, bool isRemove)
	{
	}

	private void UpdateGuildWarGuildsInfo(IReadOnlyList<NetworkGuildInfo> guildsInfo, bool isRemove)
	{
	}

	private void UpdateGuildWarActions(IReadOnlyList<NetworkGuildWarAction> guildWarActions)
	{
	}

	private void UpdateGuildWarChampions(IReadOnlyList<NetworkGuildWarChampion> guildWarChampions, bool isRemove)
	{
	}

	private void RemoveInvalidGuildFromSearch(string guildId)
	{
	}

	[AsyncStateMachine(typeof(_003CSetGuildInfoAsync_003Ed__172))]
	private UniTask SetGuildInfoAsync(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CClearGuildData_003Ed__173))]
	private UniTask ClearGuildData(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CKickedAsync_003Ed__174))]
	private UniTask KickedAsync(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CLoadArenaPlayerInfo_003Ed__175))]
	private UniTask<(IDataModelArenaPlayer, NetworkGuildInfo)> LoadArenaPlayerInfo(IDataModelArenaPlayer arenaPlayer, NetworkGuildInfo guildInfo, bool isShowPreloader, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CLoadArenaPlayerInfo_003Ed__176))]
	private UniTask<(IDataModelArenaPlayer, NetworkGuildInfo)> LoadArenaPlayerInfo(NetworkGuildWarChampion champion, NetworkGuildInfo guildInfo, bool attackDeck, bool isShowPreloader, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CLoadGuildInfo_003Ed__177))]
	private UniTask LoadGuildInfo(string guildId, bool isShowPreloader, bool isDisableSendWars, CancellationToken token)
	{
		return default;
	}

	private void OnUpdateGuildInfo(IEventBase eventBase)
	{
	}

	private void GuildChangedInvoke(NetworkGuildInfo guildInfo, GuildChangeStatsType type = GuildChangeStatsType.None)
	{
	}

	private void GuildBossesValidateDamages()
	{
	}

	private void GuildBossesChangedInvoke()
	{
	}

	private void OnGuildInfoUpdatedInvoke()
	{
	}

	private void GuildWarsChangedInvoke()
	{
	}

	private void ArenaPlayerChangedInvoke(IDataModelArenaPlayer arenaPlayer, NetworkGuildInfo guildInfo)
	{
	}

	private void DataEventGuildFragmentsHelpChangedHandler(IEventBase eventBase)
	{
	}

	private void OmArenaPlayerLeave(IEventBase eventBase)
	{
	}

	[AsyncStateMachine(typeof(_003CTimeOutRemoveFragmentsHelp_003Ed__187))]
	private UniTask TimeOutRemoveFragmentsHelp(CancellationToken token)
	{
		return default;
	}

	private void OnReceivedChannelMessage(IEventBase eventBase)
	{
	}

	private GuildRole GetUserGuildRole(string userId)
	{
		return GuildRole.Leader;
	}

	[AsyncStateMachine(typeof(_003CJoinGuildInfoAsync_003Ed__190))]
	private UniTask JoinGuildInfoAsync(NetworkGuildInfo guildInfo, CancellationToken token)
	{
		return default;
	}

	private void UpdateGuild(NetworkGuildInfo guildInfo)
	{
	}

	private void UpdatePlayersCache(Dictionary<string, (IDataModelArenaPlayer, NetworkGuildInfo)> playersCache, NetworkGuildInfo guildInfo)
	{
	}

	private void UpdateArenaPlayer(IDataModelArenaPlayer arenaPlayer, NetworkGuildInfo guildInfo)
	{
	}

	private void OnPlayerIsBannedChanged()
	{
	}

	private void OnTimerUpdated()
	{
	}

	private void CheckTutorialAutoChampions()
	{
	}

	private void GuildWarsValidate()
	{
	}
}
