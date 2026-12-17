using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public abstract class VictoryDefeatWindow : AnimationBaseWindow<VictoryDefeatWindowData>, ITopPanelWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CShowOffersAsync_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CancellationToken cancellationToken;

		public VictoryDefeatWindow _003C_003E4__this;

		public DataTypes.OfferDisplayArea offerDisplayArea;

		private IFeatureAutoGrinding _003CfeatureAutoGrinding_003E5__2;

		private Cysharp.Threading.Tasks.YieldAwaitable.Awaiter _003C_003Eu__1;

		private UniTask.Awaiter _003C_003Eu__2;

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

	[Header("Common")]
	[SerializeField]
	protected Image baseBackground;

	[SerializeField]
	protected CanvasGroup defaultBackground;

	[Space]
	[SerializeField]
	protected TMP_Text titleText;

	[SerializeField]
	protected TMP_Text subTitleText;

	[SerializeField]
	[Space]
	protected CanvasGroup infoPanel;

	[SerializeField]
	protected CanvasGroup buttonsPanel;

	[SerializeField]
	protected LootPanel lootPanel;

	[SerializeField]
	[Header("Ribbon")]
	[Space]
	protected VictoryDefeatRibbon defeatRibbon;

	[SerializeField]
	protected VictoryDefeatRibbon victoryRibbon;

	[SerializeField]
	protected GameObject adButtonState;

	[SerializeField]
	protected AdButton adButton;

	[SerializeField]
	protected TopPanel topPanel;

	[SerializeField]
	protected MoneyBoxWidget moneyBoxWidget;

	protected VictoryDefeatRibbon CurrentRibbon;

	protected IFeatureResources FeatureResources;

	protected IFeatureBattle FeatureBattle;

	protected IFeaturePreBattleWindows FeaturePreBattleWindows;

	protected IFeatureAdRewards FeatureAdRewards;

	protected IFeatureAdInterstitial FeatureAdInterstitial;

	protected IFeatureRank FeatureRank;

	protected IConfigAdRewardsBattleRewardLoot AdRewardLoot;

	protected bool WaitAdInterstitial;

	private CancellationTokenSource windowCancellationToken;

	protected List<Action> ButtonActions;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public ITopPanel TopPanel => null;

	public override void OnCreate()
	{
	}

	protected override void OnOpen()
	{
	}

	protected override void ResetWindow()
	{
	}

	public override void OnBack()
	{
	}

	public void OnButtonClick(int buttonIndex)
	{
	}

	protected override void PlayAnimation()
	{
	}

	protected virtual void AnimationStage1()
	{
	}

	protected virtual void AnimationStage2()
	{
	}

	protected virtual void AnimationStage3()
	{
	}

	protected virtual void AnimationStage4()
	{
	}

	protected virtual void AnimationStage5()
	{
	}

	protected virtual void AnimationStage6()
	{
	}

	protected virtual void AnimationStage7()
	{
	}

	private void OnAdRewardBattleRewardShowed(IReadOnlyList<IDataModelItem> rewards, IReadOnlyList<IDataModelItem> applyRewards)
	{
	}

	protected virtual void SetupAdReward(bool isChangeState)
	{
	}

	protected void SetAdReward(bool isAdReward, int randomSeed, IConfigAdRewardsBattleRewardLoot adRewardLoot, SourceData source, bool isChangeState)
	{
	}

	protected void ShowOffers(DataTypes.OfferDisplayArea offerDisplayArea)
	{
	}

	protected void OnAfterInterstitial()
	{
	}

	[AsyncStateMachine(typeof(_003CShowOffersAsync_003Ed__46))]
	private UniTask ShowOffersAsync(DataTypes.OfferDisplayArea offerDisplayArea, CancellationToken cancellationToken)
	{
		return default;
	}
}
