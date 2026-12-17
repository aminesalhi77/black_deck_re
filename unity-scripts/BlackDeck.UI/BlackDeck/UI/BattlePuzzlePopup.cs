using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class BattlePuzzlePopup : BaseWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CCompletePuzzleHandlerAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool isVictory;

		public BattlePuzzlePopup _003C_003E4__this;

		public CancellationToken token;

		private UniTask<DataRequestCompleteBattlePuzzle>.Awaiter _003C_003Eu__1;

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
	private LootPanel _lootPanel;

	[Space]
	[SerializeField]
	private DefaultButton _enablePlayButton;

	[SerializeField]
	private TextMeshProUGUI _enableButtonText;

	[SerializeField]
	[Space]
	private GameObject _disableButton;

	[SerializeField]
	private TextMeshProUGUI _disableButtonText;

	private const string DISABLE_BUTTON_FORMAT = "<size=70><sprite name=Lock></size> <sprite name=Star> {0}/{1}";

	private IFeatureMiniGames _featureMiniGames;

	private IFeatureCampaign _featureCampaign;

	[CompilerGenerated]
	private Action m_OnStateChanged;

	public override ConfigEnums.WindowType WindowType => ConfigEnums.WindowType.None;

	public event Action OnStateChanged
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

	public override void OnCreate()
	{
	}

	public override void ResetElement()
	{
	}

	public override void Hide(bool animated = true)
	{
	}

	protected override void OnOpen()
	{
	}

	private void UpdateState()
	{
	}

	private void PlayClickHandler()
	{
	}

	private void CompletePuzzleHandler(bool isVictory)
	{
	}

	[AsyncStateMachine(typeof(_003CCompletePuzzleHandlerAsync_003Ed__20))]
	private UniTask CompletePuzzleHandlerAsync(bool isVictory, CancellationToken token)
	{
		return default;
	}
}
