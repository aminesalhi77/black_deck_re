using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GodsPromoteWindow : BaseWindowWithData<CardUpgradeWindowData>, ITopPanelWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CPromoteAsync_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GodsPromoteWindow _003C_003E4__this;

		public CancellationToken token;

		private IDeckCard _003ColdCard_003E5__2;

		private UniTask<DataRequestGodPromote>.Awaiter _003C_003Eu__1;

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
	private TMP_Text titleLabel;

	[SerializeField]
	private TMP_Text subtitleLabel;

	[Space]
	[SerializeField]
	private TopPanel topPanel;

	[SerializeField]
	private GodCard card;

	[SerializeField]
	private GodStars godStars;

	[SerializeField]
	private TMP_Text priceLabel;

	[SerializeField]
	private TMP_Text rewardLabel;

	[SerializeField]
	private UpgradeParamPanel strengthParamPanel;

	[SerializeField]
	private UpgradeParamPanel healthParamPanel;

	[SerializeField]
	private SkillUpgradePanel[] skillUpgradePanel;

	[SerializeField]
	private GameObject maxState;

	[SerializeField]
	private GameObject buttonNormalState;

	[SerializeField]
	private GameObject buttonMaxState;

	[SerializeField]
	private Transform maxStateRoot;

	private IFeatureGods _featureGods;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureTutorial _featureTutorial;

	private IDeckCard _upgradedCard;

	private IDeckCard _deckCard;

	private UniTask _promoteTask;

	private int _price;

	private bool _isMaxState;

	private readonly List<SkillSlot> _skillSlots;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public ITopPanel TopPanel => null;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	public override void OnVisible()
	{
	}

	protected override void OnClose()
	{
	}

	protected override void ResetWindow()
	{
	}

	public void OnPromoteClick()
	{
	}

	private void TriggerOpen()
	{
	}

	private void OnCardChanged(IDeckCard deckCard)
	{
	}

	private void SetupStrength()
	{
	}

	private void SetupAbility(ConfigEnums.AbilitySlot slot, SkillUpgradePanel skillUpgradePanel)
	{
	}

	private void SetupMaxAbility(ConfigEnums.AbilitySlot slot)
	{
	}

	[AsyncStateMachine(typeof(_003CPromoteAsync_003Ed__38))]
	private UniTask PromoteAsync(CancellationToken token)
	{
		return default;
	}
}
