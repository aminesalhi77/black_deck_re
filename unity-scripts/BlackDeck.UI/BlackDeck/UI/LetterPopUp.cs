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

public class LetterPopUp : BaseWindowWithData<LetterPopUpWindowData>
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003COnClaimTapAsync_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public LetterPopUp _003C_003E4__this;

		public CancellationToken token;

		private UniTask<IReadOnlyList<IDataModelItem>>.Awaiter _003C_003Eu__1;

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
	private GameObject imageState;

	[SerializeField]
	private GameObject rewardsState;

	[SerializeField]
	private GameObject okButtonState;

	[SerializeField]
	private GameObject actionButtonState;

	[SerializeField]
	private GameObject claimButtonState;

	[SerializeField]
	private GameObject closeButtonState;

	[SerializeField]
	private GameObject dateState;

	[SerializeField]
	private GameObject actionPanelState;

	[SerializeField]
	private TMP_Text titleText;

	[SerializeField]
	private TMP_Text dateText;

	[SerializeField]
	private TMP_Text messageText;

	[SerializeField]
	private TMP_Text buttonText;

	[SerializeField]
	private RectTransform contentRect;

	[SerializeField]
	private EffectScroll messageScroll;

	[SerializeField]
	private RectTransform messageRect;

	[SerializeField]
	private DownloadImage image;

	[SerializeField]
	private Image separateLineImage;

	[SerializeField]
	private RectTransform discordState;

	[SerializeField]
	private EffectScroll rewardsScroll;

	[SerializeField]
	private RectTransform rewardsRoot;

	[SerializeField]
	private float messageHeightMax;

	[SerializeField]
	private int rewardsVisibleMax;

	private IFeatureMail _featureMail;

	private IFeatureTransitionTooltips _featureTransitionTooltips;

	private IFeatureRewards _featureRewards;

	private IFeatureApplication _featureApplication;

	private IFeatureSupport _featureSupport;

	private IDataModelLetter _dataLetter;

	private readonly List<LetterRewardBigItem> _items;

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

	public void OnClaimTap()
	{
	}

	public void OnDiscordTap()
	{
	}

	public void OnActionTap()
	{
	}

	[AsyncStateMachine(typeof(_003COnClaimTapAsync_003Ed__38))]
	private UniTaskVoid OnClaimTapAsync(CancellationToken token)
	{
		return default;
	}

	private void AfterClaim()
	{
	}

	private void UpdateInfo(IDataModelLetter dataLetter)
	{
	}

	private void OnLettersChanged()
	{
	}
}
