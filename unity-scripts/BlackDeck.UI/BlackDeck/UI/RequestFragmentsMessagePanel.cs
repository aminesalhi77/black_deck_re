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

public class RequestFragmentsMessagePanel : BaseMessagePanel
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CRequestFragmentsSendHelpAsync_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RequestFragmentsMessagePanel _003C_003E4__this;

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
	private TMP_Text headerText;

	[SerializeField]
	[Space]
	private DownloadImage cardImage;

	[SerializeField]
	private Image cardBorderImage;

	[Space]
	[SerializeField]
	private GameObject glowEffect;

	[SerializeField]
	private GameObject infoButton;

	[SerializeField]
	private RectTransform infoButtonRect;

	[SerializeField]
	[Space]
	private TMP_Text fragmentCountText;

	[Space]
	[SerializeField]
	private SwapStateButton donateSwapStateButton;

	[SerializeField]
	private Image donateButtonLockImage;

	[SerializeField]
	private TMP_Text donateButtonText;

	[Space]
	[SerializeField]
	private GameObject checkButton;

	[SerializeField]
	private RectTransform checkButtonRect;

	[SerializeField]
	[Space]
	private Slider progressSlider;

	[SerializeField]
	private TMP_Text progressText;

	[SerializeField]
	[Space]
	private UserButton userButton;

	[Space]
	[SerializeField]
	private RectTransform bgRect;

	[SerializeField]
	private EffectGradientText nameGoldEffect;

	private readonly string _cardSpriteFormat;

	private readonly string _progressFormat;

	private IConfig _config;

	private ILocalization _localization;

	private IFeatureFragmentSummon _featureFragmentSummon;

	private IFeatureGuilds _featureGuilds;

	private IFeaturePreBattleWindows _featurePreBattleWindows;

	private IFeatureResources _featureResources;

	private IFeatureCardCollection _featureCardCollection;

	private IFeatureArena _featureArena;

	private IChatMessageFragmentsRequest _message;

	private bool _isMyRequest;

	private readonly float _bgOffsetX;

	private readonly float _bgRotationY;

	private readonly string _localizeWindowsKey;

	private readonly string _localizeInfoKey;

	public override void OnCreate()
	{
	}

	public override void Setup(IBaseChatMessage chatMessage)
	{
	}

	public override float GetHeight(IBaseChatMessage chatMessage)
	{
		return 0f;
	}

	public override void ResetElement()
	{
	}

	public void OnCardFragmentButtonTap()
	{
	}

	public void OnCheckButtonTap()
	{
	}

	public void OnInfoButtonTap()
	{
	}

	public void OnDonateButtonTap()
	{
	}

	[AsyncStateMachine(typeof(_003CRequestFragmentsSendHelpAsync_003Ed__41))]
	private UniTask RequestFragmentsSendHelpAsync(CancellationToken token)
	{
		return default;
	}

	private void OnFragmentsSendHelpEnd(string helpId, IReadOnlyList<IDataModelItem> loot)
	{
	}

	private void DataEventGuildFragmentsHelpChangedHandler(IEventBase eventBase)
	{
	}

	private void DataEventGuildFragmentsSendEnd(IEventBase eventBase)
	{
	}

	private void OnResourcesChanged()
	{
	}

	private void OnUserRoleChanged(bool isPromoted)
	{
	}

	private void CheckDonateButtons(IConfigCard cardConfig, int shardsCount)
	{
	}
}
