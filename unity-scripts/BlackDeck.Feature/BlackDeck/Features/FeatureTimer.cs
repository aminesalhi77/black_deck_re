using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Data;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

public class FeatureTimer : FeatureBase, IFeatureTimer, IFeature, IFeatureOnApplicationResume
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003COnApplicationResume_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FeatureTimer _003C_003E4__this;

		private CancellationToken _003Ctoken_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private UniTask<bool>.Awaiter _003C_003Eu__2;

		private UniTask<NetworkGuildInfo>.Awaiter _003C_003Eu__3;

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

	private IFeatureApplication _featureApplication;

	private IFeaturePlayer _featurePlayer;

	private IFeatureSubscribe _featureSubscribe;

	private IFeatureOfferwall _featureOfferwall;

	private IFeatureGuilds _featureGuilds;

	private IFeatureDeepLink _featureDeepLink;

	private DataFeatureTimer _dataFeatureTimer;

	private DataFeatureResources _dataFeatureResources;

	private DataFeatureRank _dataFeatureRank;

	private DateTime _requestGuildInfoNextTime;

	[CompilerGenerated]
	private Action m_OnTimerUpdated;

	[CompilerGenerated]
	private Action m_OnDayCircleChanged;

	private RepeatedTimerAction? _timerUpdateTask;

	public bool IsAvailable => false;

	public event Action OnTimerUpdated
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

	public event Action OnDayCircleChanged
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

	public DateTime GetServerTime()
	{
		return default;
	}

	public DateTime GetUtcTime()
	{
		return default;
	}

	public DateTime GetTime()
	{
		return default;
	}

	public DateTime GetTime(TimeSpan shift)
	{
		return default;
	}

	public DateTime GetTimer(TimersType timerType)
	{
		return default;
	}

	public TimeSpan GetLeftTime(TimersType timerType)
	{
		return default;
	}

	public TimeSpan GetLeftTime(DateTime dataTime)
	{
		return default;
	}

	public TimeSpan GetTemporaryResourceLeftTime(ConfigEnums.ResourceType resource)
	{
		return default;
	}

	public TimeSpan GetResourceLeftTime(ConfigEnums.ResourceType resource)
	{
		return default;
	}

	public TimeSpan GetPassedTime(IDataPlayer dataPlayer, TimersType timerType)
	{
		return default;
	}

	public TimeSpan GetPassedTime(DateTime dataTime)
	{
		return default;
	}

	[AsyncStateMachine(typeof(_003COnApplicationResume_003Ed__32))]
	public UniTask OnApplicationResume()
	{
		return default;
	}

	private void InvokeOnDayCircleChanged()
	{
	}

	private DateTime GetTime(IDataPlayer dataPlayer)
	{
		return default;
	}

	private void OnTimerUpdatedHandler()
	{
	}
}
