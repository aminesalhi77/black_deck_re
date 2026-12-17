using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlackDeck.UI;

public class UpgradeCardAfterBattleUI : PoolElement
{
	public enum BackgroundColor
	{
		Gray = 0,
		Brown = 1
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass23_0
	{
		public UpgradeCardAfterBattleUI _003C_003E4__this;

		public float valueEnd;
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003CPlayAnimations_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UpgradeCardAfterBattleUI _003C_003E4__this;

		public float delay;

		public CancellationToken token;

		private _003C_003Ec__DisplayClass23_0 _003C_003E8__1;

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
	private Image backgroundImage;

	[SerializeField]
	private DownloadImage cardImage;

	[SerializeField]
	private PanelCardRarity panelCardRarity;

	[Space]
	[SerializeField]
	private TMP_Text expText;

	[SerializeField]
	[Space]
	private StarsPanel starsPanel;

	[SerializeField]
	private TMP_Text levelText;

	[Space]
	[SerializeField]
	private Slider levelProgressSlider;

	[SerializeField]
	[Space]
	private TMP_Text levelUpText;

	[SerializeField]
	private ParticlePlay levelUpFX;

	[SerializeField]
	[Space]
	private List<Sprite> sprites;

	[Space]
	[SerializeField]
	private Image progressBarImage;

	[SerializeField]
	private Sprite progressBarBaseSprite;

	[SerializeField]
	private Sprite progressBarBoostSprite;

	private ICardLevelProgress _cardLevelProgress;

	private IDeckCard _deckCard;

	private Tween? _levelProgressSliderTween;

	private bool _isSetUp;

	private int _cardRank;

	private int _maxLevel;

	private static readonly Color Yellow;

	public void Setup(IDeckCard deckCard, ICardLevelProgress cardProgress, BackgroundColor color = BackgroundColor.Gray)
	{
	}

	[ContextMenu("PlayAnimations")]
	public void PlayAnimations()
	{
	}

	[AsyncStateMachine(typeof(_003CPlayAnimations_003Ed__23))]
	public UniTask PlayAnimations(float delay, CancellationToken token)
	{
		return default;
	}

	private void PlayAnimationsFX()
	{
	}

	public void OnButtonClick()
	{
	}

	public override void ResetElement()
	{
	}
}
