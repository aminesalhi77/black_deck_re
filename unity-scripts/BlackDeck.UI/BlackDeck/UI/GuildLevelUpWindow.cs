using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Coffee.UIEffects;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace BlackDeck.UI;

public class GuildLevelUpWindow : BaseWindow, IGuildWindow
{
	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CGuildLevelUpRequestAsync_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuildLevelUpWindow _003C_003E4__this;

		public CancellationToken token;

		private UniTask<DataRequestGuildLevelUp>.Awaiter _003C_003Eu__1;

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
	private DownloadImage backgroundImage;

	[SerializeField]
	private CanvasGroup bgCanvasGroup;

	[SerializeField]
	private CanvasGroup effectCanvas;

	[SerializeField]
	private CanvasGroup fxCanvas;

	[SerializeField]
	private CanvasGroup titleCanvas;

	[Space]
	[SerializeField]
	private GuildIconName guildIconName;

	[SerializeField]
	[Space]
	private RectTransform effectRoot;

	[Space]
	[SerializeField]
	private RectTransform wingsRoot;

	[SerializeField]
	private RectTransform leftWingTr;

	[SerializeField]
	private RectTransform rightWingTr;

	[Space]
	[SerializeField]
	private RectTransform circleRoot;

	[SerializeField]
	[Space]
	private RectTransform titleRoot;

	[SerializeField]
	private TMP_Text reachedLevelText;

	[SerializeField]
	[Space]
	private UIShiny titleShiny;

	[SerializeField]
	[Space]
	private GameObject newFeaturesBlockState;

	[SerializeField]
	private GameObject rewardBlockSpaceState;

	[SerializeField]
	[Space]
	private LootPanel rewardLootPanel;

	[SerializeField]
	private EffectScroll newFeaturesScroll;

	private IFeatureGuilds _featureGuilds;

	private IFeatureRewards _featureRewards;

	private IReadOnlyList<IDataModelItem> _mergedRewards;

	private int _newGuildLevel;

	private int _newShopSlotsCount;

	private readonly List<GuildLevelFeatureItem> _guildLevelFeatureItems;

	private bool _animated;

	private UniTask _levelUpRequestTask;

	private Sequence _startAnimation;

	private Quaternion _leftWingTrRotation;

	private Quaternion _rightWingTrRotation;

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

	public void OnNextButtonTap()
	{
	}

	[AsyncStateMachine(typeof(_003CGuildLevelUpRequestAsync_003Ed__35))]
	private UniTask GuildLevelUpRequestAsync(CancellationToken token)
	{
		return default;
	}

	private void PlayAppearAnimation()
	{
	}

	private void AnimationCallback()
	{
	}
}
