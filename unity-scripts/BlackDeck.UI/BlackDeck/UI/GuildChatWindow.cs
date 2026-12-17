using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildChatWindow : BaseWindow, ITopPanelWindow, IGuildWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CEnableUpdateNewCountAsync_003Ed__84 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public GuildChatWindow _003C_003E4__this;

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
	private struct _003COnMessageSendAsync_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string messageText;

		public GuildChatWindow _003C_003E4__this;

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
	private struct _003COnUpdateMessagesAsync_003Ed__62 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public GuildChatWindow _003C_003E4__this;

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
	private struct _003CSetScrollShiftAsync_003Ed__83 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public GuildChatWindow _003C_003E4__this;

		public float shift;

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
	private struct _003CSetupAsync_003Ed__59 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public GuildChatWindow _003C_003E4__this;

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
	private struct _003CUpdateFragmentsCountsAsync_003Ed__75 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public GuildChatWindow _003C_003E4__this;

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
	private struct _003CUpdateNewCountAsync_003Ed__73 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public GuildChatWindow _003C_003E4__this;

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
	private struct _003CUpdateUserInfoAsync_003Ed__78 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public GuildChatWindow _003C_003E4__this;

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

	[SerializeField]
	private TopPanel topPanel;

	[SerializeField]
	private DownloadImage backgroundImage;

	[SerializeField]
	private GameObject normalState;

	[SerializeField]
	private GameObject loadingState;

	[SerializeField]
	private RectTransform canvasRectTransform;

	[SerializeField]
	private GuildIcon guildIcon;

	[SerializeField]
	private ChatLoadingDynamicScroll chatLoadingDynamicScroll;

	[SerializeField]
	private CanvasGroup scrollCanvasGroup;

	[SerializeField]
	private TMP_Text onlineText;

	[SerializeField]
	private TMP_InputField messagesInput;

	[SerializeField]
	private TMP_Text announcementText;

	[SerializeField]
	private TMP_Text newCountText;

	[SerializeField]
	private TMP_Text fragmentsUpCountText;

	[SerializeField]
	private TMP_Text fragmentsDownCountText;

	[SerializeField]
	private RectTransform announcementRect;

	[SerializeField]
	private RectTransform fragmentsArrowUpRect;

	[SerializeField]
	private GameObject announcementPanelState;

	[SerializeField]
	private GameObject openAnnouncementButtonState;

	[SerializeField]
	private GameObject arrowDownState;

	[SerializeField]
	private GameObject newCountState;

	[SerializeField]
	private GameObject fragmentsUpCountState;

	[SerializeField]
	private GameObject fragmentsDownCountState;

	[SerializeField]
	private RequestFragmentsButton requestFragmentsButton;

	[SerializeField]
	private float keyboardShift;

	[SerializeField]
	private int announcementHeightMin;

	private IFeatureGuilds _featureGuilds;

	private IFeatureGuildChat _featureGuildChat;

	private IFeatureArena _featureArena;

	private IChatNewMessagesLabel _newMessagesLabel;

	private string _lastReadMessageId;

	private long _lastReadMessageCreateTime;

	private Tween _arrowTween;

	private IBaseChatMessage _oldMessage;

	private IBaseChatMessage _newMessage;

	private int _keyboardHeight;

	private float _keyboardHeightFloat;

	private bool _isEnableUpdateNewCount;

	private int _startContentTop;

	private Vector2 _startFragmentsArrowUpRectAnchoredPosition;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public ITopPanel TopPanel => null;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void OnClose()
	{
	}

	protected override void ResetWindow()
	{
	}

	public void OnGuildTap()
	{
	}

	public void OnMessageTap()
	{
	}

	public void OnMessageSend(string messageText)
	{
	}

	public void OnOpenAnnouncementTap()
	{
	}

	public void OnCloseAnnouncementTap()
	{
	}

	public void OnScrollChanged(Vector2 position)
	{
	}

	private void LateUpdate()
	{
	}

	[AsyncStateMachine(typeof(_003COnMessageSendAsync_003Ed__54))]
	private UniTask OnMessageSendAsync(string messageText, CancellationToken token)
	{
		return default;
	}

	public void OnArrowDownTap()
	{
	}

	public void OnFragmentsArrowTap(bool isUp)
	{
	}

	private void OnArrowDownEnd()
	{
	}

	private void OnFragmentsArrowEnd()
	{
	}

	[AsyncStateMachine(typeof(_003CSetupAsync_003Ed__59))]
	private UniTaskVoid SetupAsync(CancellationToken token)
	{
		return default;
	}

	private void OnWorkChatChanged()
	{
	}

	private void OnUpdateMessages()
	{
	}

	[AsyncStateMachine(typeof(_003COnUpdateMessagesAsync_003Ed__62))]
	private UniTask OnUpdateMessagesAsync(CancellationToken token)
	{
		return default;
	}

	private IEnumerable<MessageDynamic> GetMessages()
	{
		return null;
	}

	private void SetupRequestFragmentButton()
	{
	}

	private void UpdateUsersOnline(int onlineAmount)
	{
	}

	private char OnGuildChatMessageValidate(string input, int charIndex, char addedChar)
	{
		return '\0';
	}

	private void RefreshGuild(NetworkGuildInfo guildInfo)
	{
	}

	private void OnGuildChanged(NetworkGuildInfo guildInfo)
	{
	}

	private void UpdateAnnouncementPanel()
	{
	}

	private void OnLoadingStart(bool isNext)
	{
	}

	private void CheckSaveLastReadMessage()
	{
	}

	private void UpdateNewCount()
	{
	}

	[AsyncStateMachine(typeof(_003CUpdateNewCountAsync_003Ed__73))]
	private UniTask UpdateNewCountAsync(CancellationToken token)
	{
		return default;
	}

	private void UpdateFragmentsCounts()
	{
	}

	[AsyncStateMachine(typeof(_003CUpdateFragmentsCountsAsync_003Ed__75))]
	private UniTask UpdateFragmentsCountsAsync(CancellationToken token)
	{
		return default;
	}

	private void SetFragmentsCountState(int fragmentsCount, GameObject fragmentsCountState, TMP_Text fragmentsCountText)
	{
	}

	private void UpdateUserInfo()
	{
	}

	[AsyncStateMachine(typeof(_003CUpdateUserInfoAsync_003Ed__78))]
	private UniTask UpdateUserInfoAsync(CancellationToken token)
	{
		return default;
	}

	private void SetKeyboardHeight(int newKeyboardHeight, float newKeyboardHeightFloat)
	{
	}

	private void Update()
	{
	}

	private void ReadAnnouncement()
	{
	}

	private int GetKeyboardSize()
	{
		return 0;
	}

	[AsyncStateMachine(typeof(_003CSetScrollShiftAsync_003Ed__83))]
	private UniTask SetScrollShiftAsync(float shift, CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CEnableUpdateNewCountAsync_003Ed__84))]
	private UniTask EnableUpdateNewCountAsync(CancellationToken token)
	{
		return default;
	}

	private void SetScrollShift(float shift, bool isFirstPass)
	{
	}
}
