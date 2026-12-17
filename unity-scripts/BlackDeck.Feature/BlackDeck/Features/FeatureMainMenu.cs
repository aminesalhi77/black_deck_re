using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

public class FeatureMainMenu : FeatureBase, IFeatureMainMenu, IFeature
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003COpenMainMenuWindow_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureMainMenu _003C_003E4__this;

		public CancellationToken token;

		private bool _003CcompleteBattleTutorial_003E5__2;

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
	private struct _003CShowPopups_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureMainMenu _003C_003E4__this;

		public bool full;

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
	private struct _003CWaitForMiniGame_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureMainMenu _003C_003E4__this;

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

	private static readonly ILogger? Logger;

	private IFeaturePreBattleWindows _featurePreBattleWindows;

	private IFeatureTutorial _featureTutorial;

	private IFeatureMiniGames _featureMiniGames;

	private IFeatureMail _featureMail;

	private IFeatureOffers _featureOffers;

	private IFeaturePlayer _featurePlayer;

	private IFeatureOfferwall _featureOfferwall;

	private IFeatureIAP _featureIap;

	private bool _isFirstCheckCompleted;

	public bool IsFirstOpenMainMenu { get; set; }

	public override void OnInitialized()
	{
	}

	[AsyncStateMachine(typeof(_003COpenMainMenuWindow_003Ed__15))]
	public UniTask OpenMainMenuWindow(CancellationToken token)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003CWaitForMiniGame_003Ed__16))]
	private UniTask WaitForMiniGame(CancellationToken token)
	{
		return default;
	}

	private void AfterOpenMainMenuWindow(bool full)
	{
	}

	[AsyncStateMachine(typeof(_003CShowPopups_003Ed__18))]
	private UniTask ShowPopups(bool full)
	{
		return default;
	}

	public IFeatureTutorialStage TryStartTutorial(bool trigger = true)
	{
		return null;
	}

	public void ExitToMainMenu()
	{
	}
}
