using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class SpeedUpHelpRequestPopUp : BaseWindow, IGuildWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CDelay_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken token;

		public SpeedUpHelpRequestPopUp _003C_003E4__this;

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
	private struct _003CRequestFragmentsHelpSpeedUp_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public SpeedUpHelpRequestPopUp _003C_003E4__this;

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

	[Space]
	[SerializeField]
	private TMP_Text descriptionText;

	[SerializeField]
	private TMP_Text priceText;

	private IConfigGuilds _configGuilds;

	private IFeatureGuilds _featureGuilds;

	private IFeatureTimer _featureTimer;

	private readonly string _localizeKey;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public override void OnCreate()
	{
	}

	protected override void ResetWindow()
	{
	}

	protected override void OnOpen()
	{
	}

	public void SpeedUpTap()
	{
	}

	[AsyncStateMachine(typeof(_003CRequestFragmentsHelpSpeedUp_003Ed__12))]
	private UniTaskVoid RequestFragmentsHelpSpeedUp(CancellationToken token)
	{
		return default;
	}

	private void OnTimerUpdated()
	{
	}

	private void DataEventGuildFragmentsHelpChangedHandler(IEventBase eventBase)
	{
	}

	[AsyncStateMachine(typeof(_003CDelay_003Ed__15))]
	private UniTask Delay(CancellationToken token)
	{
		return default;
	}

	private string GetCooldownTimeString()
	{
		return null;
	}
}
