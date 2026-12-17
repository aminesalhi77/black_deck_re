using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using BlackDeck;
using BlackDeck.UI;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

public class TownHallCardLevelPanel : BaseElement
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CUpgradeAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TownHallCardLevelPanel _003C_003E4__this;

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

	[SerializeField]
	private TMP_Text tabInfoText;

	[SerializeField]
	private TMP_Text currentLevelText;

	[SerializeField]
	private CardLevelParamPanel upgradeParamPanel;

	[SerializeField]
	private TMP_Text infoText;

	[SerializeField]
	private GameObject upgradeButtonState;

	[SerializeField]
	private GameObject maxUpgradeButtonState;

	[SerializeField]
	private TMP_Text upgradePriceText;

	[SerializeField]
	private UpgradeLabelPanel[] labelEffectPanels;

	[SerializeField]
	private ParticlePlay upgradeParticle;

	[SerializeField]
	private float upgradeTextBounceDuration;

	private IFeatureCardLevelCap _featureCardLevelCap;

	private UniTask _upgradeTask;

	private const string UpgradeButtonTextFormat = "<size=115%><sprite name=CardLevelPoint></size> {0}";

	public override void OnCreate()
	{
	}

	public void Setup()
	{
	}

	public override void ResetElement()
	{
	}

	private void OnCardLevelCapUpgradedHandler()
	{
	}

	private void UpdateCurrentLevelPanel()
	{
	}

	private void UpdateUpgradeLevelPanel()
	{
	}

	private void UpdateUpgradeButton()
	{
	}

	public void OnUpgradeTapHandler()
	{
	}

	public void OnUpgradePressHandler()
	{
	}

	[AsyncStateMachine(typeof(_003CUpgradeAsync_003Ed__22))]
	private UniTask UpgradeAsync(CancellationToken token)
	{
		return default;
	}

	private void UpgradeAnimation()
	{
	}

	public void OnFindTapHandler()
	{
	}
}
