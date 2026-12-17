using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Helpshift;

namespace BlackDeck.Features;

public class FeatureSupport : FeatureBase, IFeatureSupport, IFeature, IHelpshiftEventsListener
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CCheckUnreadMessageProcess_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureSupport _003C_003E4__this;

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

	private bool _isLoggedIn;

	private HelpshiftSdk _helpshift;

	[CompilerGenerated]
	private Action m_OnNewMessageCounterChanged;

	public int NewMessageCounter { get; private set; }

	public event Action OnNewMessageCounterChanged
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

	public void ShowSupport(string reason = null, string description = null)
	{
	}

	public void Initialize()
	{
	}

	public override void OnDispose()
	{
	}

	private void RegisterPushToken(string notificationToken)
	{
	}

	private void HelpshiftSdkSetPushToken()
	{
	}

	private void HelpshiftSdkLogin()
	{
	}

	private void HelpshiftSdkInit()
	{
	}

	private Dictionary<string, object> GetLocalApiConfig(string reason)
	{
		return null;
	}

	private Dictionary<string, string> GetCustomMetadata()
	{
		return null;
	}

	private Dictionary<string, object> GetCustomIssueFields(string reason)
	{
		return null;
	}

	private string GetHelpshiftLocale(string gameLanguage)
	{
		return null;
	}

	[AsyncStateMachine(typeof(_003CCheckUnreadMessageProcess_003Ed__20))]
	private UniTask CheckUnreadMessageProcess()
	{
		return default;
	}

	void IHelpshiftEventsListener.HandleHelpshiftEvent(string eventName, Dictionary<string, object> eventData)
	{
	}

	void IHelpshiftEventsListener.AuthenticationFailedForUser(HelpshiftAuthenticationFailureReason reason)
	{
	}
}
