using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck.Data;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using JetBrains.Annotations;

namespace BlackDeck.Features;

[UsedImplicitly]
public class FeatureGodsSummon : FeatureBase, IFeatureGodsSummon, IFeature
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSummon_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IReadOnlyList<ISummonItem>> _003C_003Et__builder;

		public FeatureGodsSummon _003C_003E4__this;

		public int amount;

		public ConfigEnums.ResourceType resource;

		public int price;

		public CancellationToken token;

		private DataRequestGodsSummon _003Crequest_003E5__2;

		private UniTask<DataRequestGodsSummon>.Awaiter _003C_003Eu__1;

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

	private IFeatureGods _featureGods;

	private IFeatureTutorial _featureTutorial;

	private bool _isSummonProcess;

	public override void OnInitialized()
	{
	}

	[AsyncStateMachine(typeof(_003CSummon_003Ed__4))]
	public UniTask<IReadOnlyList<ISummonItem>> Summon(int amount, ConfigEnums.ResourceType resource, int price, CancellationToken token)
	{
		return default;
	}

	public List<string> GetTopPowerIds()
	{
		return null;
	}

	public int GetSummonGemPrice()
	{
		return 0;
	}

	public int GetSummonGemPrice10()
	{
		return 0;
	}

	public bool CheckSummonGemPrice(int amount)
	{
		return false;
	}

	public bool CheckSummonGemPrice10()
	{
		return false;
	}
}
