using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildMessagePopUp : BaseWindow, IGuildWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CPublishAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public GuildMessagePopUp _003C_003E4__this;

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

	[SerializeField]
	private InputPanel messageInput;

	[SerializeField]
	private SwapStateButton publishButton;

	[SerializeField]
	private SwapStateButton clearMessageButton;

	[SerializeField]
	private TimerBarUI timerBar;

	private IFeatureGuilds _featureGuilds;

	private IFeatureTimer _featureTimer;

	private TimeSpan _cooldownTimeLeft;

	private GuildRole _currentRole;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public void OnPublishTap()
	{
	}

	public void OnClearMessageTap()
	{
	}

	private void InitUiElements()
	{
	}

	private void CleanMessageText()
	{
	}

	private void OnInputChanged()
	{
	}

	private void OnTimerUpdated()
	{
	}

	private void UpdateTimerBar()
	{
	}

	private void UpdatePublishButtonState()
	{
	}

	private void UpdateClearMessageButtonState(string? message)
	{
	}

	private void UpdateInputField(string? message)
	{
	}

	private void OnAnnouncementChanged(string announcementMessage)
	{
	}

	private bool CanPublish()
	{
		return false;
	}

	private char OnGuildAnnouncementValidate(string input, int charIndex, char addedChar)
	{
		return '\0';
	}

	[AsyncStateMachine(typeof(_003CPublishAsync_003Ed__26))]
	private UniTaskVoid PublishAsync(CancellationToken token)
	{
		return default;
	}

	private void OnGuildChanged(NetworkGuildInfo guildInfo)
	{
	}
}
