using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

namespace BlackDeck.UI;

public class AscensionWindow : BaseWindowWithData<AscensionWindowData>, ITopPanelWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CSendStatistics_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AscensionWindow _003C_003E4__this;

		public CancellationToken token;

		private Dictionary<string, int> _003CaddStatistics_003E5__2;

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
	[Header("Unique")]
	private TopPanel topPanel;

	[SerializeField]
	private CardUI mainCard;

	[SerializeField]
	private GameObject ascensionAlertState;

	[SerializeField]
	private GameObject ascensionMaxAlertState;

	[SerializeField]
	private GameObject ascensionCommonAlertState;

	[SerializeField]
	private GameObject priceState;

	[SerializeField]
	private GameObject textsState;

	[SerializeField]
	private GameObject skillSlotState;

	[SerializeField]
	private GameObject artifactSlotState;

	[SerializeField]
	[Space]
	private StatParam strengthParam;

	[SerializeField]
	private StatParam antiCritChanceParam;

	[SerializeField]
	private StatParam antiCritDamageParam;

	[Space]
	[SerializeField]
	private RarityPanel rarityPanel;

	[SerializeField]
	private PricePanel[] pricePanels;

	[SerializeField]
	private SwapStateButton ascendButton;

	[SerializeField]
	private AscensionSoul[] soulViews;

	private IFeatureCardAscension _featureCardAscension;

	private IFeatureCardComparison _featureCardComparison;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureTutorial _featureTutorial;

	private bool _isUpgradeState;

	private IDeckCard _deckCard;

	private UniTask _cardAscensionTask;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public ITopPanel TopPanel => null;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	private void SetupUI(IDeckCard deckCard)
	{
	}

	protected override void ResetWindow()
	{
	}

	public override void OnVisible()
	{
	}

	protected override void AfterOpen()
	{
	}

	protected override void AfterClose()
	{
	}

	public void OnAscendTap()
	{
	}

	public void OnMixerTap()
	{
	}

	private void TriggerOpen()
	{
	}

	[AsyncStateMachine(typeof(_003CSendStatistics_003Ed__37))]
	private UniTask SendStatistics(CancellationToken token)
	{
		return default;
	}

	private void OnCardDestroyed(string id)
	{
	}

	private void UpdateAscendButton()
	{
	}

	private void UpdateSouls()
	{
	}

	private void OnCardAscension(IDataEventCardAscension eventData)
	{
	}

	private void OnPricePlus(PricePanel pricePanel)
	{
	}

	private void OnCardTap(CardUI card)
	{
	}

	private void OnMixSouls(ConfigEnums.ResourceType arg1, int arg2)
	{
	}

	private void SetupStatParam(BigNumber oldStat, BigNumber newStat, StatParam statParam, string format = "{0}")
	{
	}
}
