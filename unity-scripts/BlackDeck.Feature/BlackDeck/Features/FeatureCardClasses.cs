using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Data;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace BlackDeck.Features;

public class FeatureCardClasses : FeatureBase, IFeatureCardClasses, IFeature
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CRequestCardClassUpgrade_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SourceData source;

		public ConfigEnums.CardClassType cardClass;

		public CancellationToken token;

		private UniTask<CardClassUpgradeRequest>.Awaiter _003C_003Eu__1;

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

	private DataFeatureRank _dataFeatureRank;

	public override void OnInitialized()
	{
	}

	public string GetLocalizedCardClass(ConfigEnums.CardClassType cardClass)
	{
		return null;
	}

	public bool IsCanBuyUpgrade(int level)
	{
		return false;
	}

	[AsyncStateMachine(typeof(_003CRequestCardClassUpgrade_003Ed__4))]
	public UniTask RequestCardClassUpgrade(SourceData source, ConfigEnums.CardClassType cardClass, CancellationToken token)
	{
		return default;
	}

	public int GetAlertsCount()
	{
		return 0;
	}
}
