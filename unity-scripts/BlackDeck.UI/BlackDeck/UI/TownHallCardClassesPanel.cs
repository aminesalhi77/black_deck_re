using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class TownHallCardClassesPanel : BaseElement
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CUpgradeCardClassAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public TownHallCardClassesPanel _003C_003E4__this;

		public ConfigEnums.CardClassType cardClass;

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
	private TownHallCardClassItem[] cardClassItems;

	[Space]
	[SerializeField]
	private GameObject bottomPickState;

	[SerializeField]
	private GameObject bottomUpgradeState;

	[Space]
	[SerializeField]
	private TMP_Text upgradeInfoText;

	[SerializeField]
	private TownHallStatPanel currentStatPanel;

	[SerializeField]
	private TownHallStatPanel nextStatPanel;

	[SerializeField]
	private GameObject nextStatPanelState;

	[SerializeField]
	private GameObject arrowStatPanelState;

	[Space]
	[SerializeField]
	private GameObject upgradeButtonState;

	[SerializeField]
	private GameObject maxButtonState;

	[SerializeField]
	[Space]
	private TMP_Text priceText;

	[Space]
	[SerializeField]
	private ParticlePlay upgradeParticle;

	private IFeatureCardClasses _featureCardClasses;

	private ConfigEnums.CardClassType _selectedCardClass;

	private UniTask _upgradeTask;

	private const string PriceTextFormat = "<sprite name={0}> {1}";

	public override void OnCreate()
	{
	}

	public void Setup()
	{
	}

	public override void ResetElement()
	{
	}

	public void OnClassPointsFindButtonClick()
	{
	}

	public void UpgradeCardClassTap()
	{
	}

	[AsyncStateMachine(typeof(_003CUpgradeCardClassAsync_003Ed__21))]
	private UniTask UpgradeCardClassAsync(ConfigEnums.CardClassType cardClass, CancellationToken token)
	{
		return default;
	}

	private void OnItemSelected(ConfigEnums.CardClassType cardClass)
	{
	}

	private IDataModelCardClass? FindCardClassById(ConfigEnums.CardClassType cardClass)
	{
		return null;
	}
}
