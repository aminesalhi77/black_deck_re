using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public sealed class CardSkinResetPopUp : BaseWindowWithData<CardSkinResetPopUpData>
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CResetSkinAsync_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public CardSkinResetPopUp _003C_003E4__this;

		public CancellationToken token;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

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
	private TopPanel topPanel;

	[SerializeField]
	private TMP_Text resetDescriptionText;

	[SerializeField]
	[Space]
	private TMP_Text levelResetText;

	[SerializeField]
	[Space]
	private GameObject resourcesPanelInfoState;

	[SerializeField]
	[Space]
	private ResourcePanel[] resourcePanels;

	[Space]
	[SerializeField]
	private TMP_Text resetButtonText;

	[SerializeField]
	private TMP_Text resetPriceText;

	private ILocalization _localization;

	private IFeatureCardSkins _featureCardSkins;

	private UniTask _resetSkinTask;

	private const string LevelResetFormat = "{0} <sprite name=Arrow> 0";

	private const string ReturnAmountFormat = "+{0}";

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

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

	public void ResetSkinTap()
	{
	}

	[AsyncStateMachine(typeof(_003CResetSkinAsync_003Ed__19))]
	private UniTask ResetSkinAsync(CancellationToken token)
	{
		return default;
	}

	private void SetupReturnResources()
	{
	}
}
