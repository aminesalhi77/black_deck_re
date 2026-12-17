using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using CodeStage.AntiCheat.Detectors;
using CodeStage.AntiCheat.Genuine.CodeHash;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Play.Common;
using Google.Play.Review;
using UnityEngine;

namespace BlackDeck.Features;

public class FeatureApplication : FeatureBase, IFeatureApplication, IFeature, IFeatureOnApplicationPause2, IFeatureOnApplicationResume
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CChangeServerAsync_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureApplication _003C_003E4__this;

		public CancellationToken token;

		private BackendType _003CnewBackendType_003E5__2;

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
	private struct _003COnApplicationResume_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureApplication _003C_003E4__this;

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
	private struct _003CTryShowRateUs_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private CancellationToken _003Ctoken_003E5__2;

		private ReviewManager _003CreviewManager_003E5__3;

		private PlayAsyncOperation<PlayReviewInfo, ReviewErrorCode> _003CrequestFlowOperation_003E5__4;

		private UniTask.Awaiter _003C_003Eu__1;

		private UniTask<DataRequestSetRateUsStatus>.Awaiter _003C_003Eu__2;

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
	private Action m_OnReady;

	[CompilerGenerated]
	private Action m_OnFocus;

	[CompilerGenerated]
	private Action m_OnIsBetaAvailableChanged;

	public static string BuildHash;

	private Coroutine _loadingProcess;

	public ConfigEnums.GameMode GameMode { get; set; }

	public bool IsFatalError { get; private set; }

	public bool IsReady { get; private set; }

	public bool OpenDefeatHelpDialog { get; set; }

	public bool IsBetaAvailable { get; private set; }

	public bool IsPurchasesAvailable => false;

	string IFeatureApplication.BuildHash => null;

	public event Action OnReady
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

	public event Action OnFocus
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

	public event Action OnIsBetaAvailableChanged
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

	public void Reconnect()
	{
	}

	[AsyncStateMachine(typeof(_003CTryShowRateUs_003Ed__36))]
	public UniTask TryShowRateUs()
	{
		return default;
	}

	public void OpenLink(string link)
	{
	}

	public string GetBuildInfoString()
	{
		return null;
	}

	public bool IsValidBundles()
	{
		return false;
	}

	public void LoadingCompleted()
	{
	}

	public void SaveStatistics()
	{
	}

	public void ChangeServer()
	{
	}

	public void SetIsBetaAvailable(bool isBetaAvailable)
	{
	}

	[AsyncStateMachine(typeof(_003CChangeServerAsync_003Ed__46))]
	private UniTask ChangeServerAsync(CancellationToken token)
	{
		return default;
	}

	private static void OnTimeCheatChecked(TimeCheatingDetector.CheckResult checkResult, TimeCheatingDetector.ErrorKind errorKind, string log)
	{
	}

	private static void OnSpeedCheatDetected()
	{
	}

	private static void OnInjectionCheatDetected(string reason)
	{
	}

	private static void OnObscuredTypeCheatDetected()
	{
	}

	private static void OnHashGenerated(HashGeneratorResult result)
	{
	}

	private void OnTutorialStageStart(IFeatureTutorialStage stage)
	{
	}

	public void OnApplicationPause()
	{
	}

	[AsyncStateMachine(typeof(_003COnApplicationResume_003Ed__54))]
	public UniTask OnApplicationResume()
	{
		return default;
	}

	private void OnNetworkEvent(NetworkEventType eventType, IError error)
	{
	}

	private void OnDataRequestError(IEventBase eventBase)
	{
	}
}
