namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class WindowVictoryMiniGame : AnimationBaseWindow<WindowDataVictoryMiniGame>
{
	private const float RIBBON_TARGET_POSITION_Y = 530; //Field offset: 0x0
	[Header("Main")]
	[SerializeField]
	private Image _baseBackground; //Field offset: 0x130
	[SerializeField]
	private CanvasGroup _defaultBackground; //Field offset: 0x138
	[SerializeField]
	[Space]
	private DefaultButton _continueButton; //Field offset: 0x140
	[SerializeField]
	private CanvasGroup _continueButtonCanvas; //Field offset: 0x148
	[SerializeField]
	[Space]
	protected CanvasGroup _infoPanel; //Field offset: 0x150
	[SerializeField]
	private LootPanel _lootPanel; //Field offset: 0x158
	[Header("Ribbon")]
	[SerializeField]
	private RectTransform _ribbonRect; //Field offset: 0x160
	[SerializeField]
	private TMP_Text _ribbonText; //Field offset: 0x168
	[SerializeField]
	private Image _ribbonShadow; //Field offset: 0x170
	[SerializeField]
	private Image _ribbonLine; //Field offset: 0x178
	[SerializeField]
	private CanvasGroup _ribbonFX; //Field offset: 0x180
	[SerializeField]
	private AnimationCurve _animationCurve; //Field offset: 0x188
	[SerializeField]
	[Space]
	private RectTransform _swordRightRect; //Field offset: 0x190
	[SerializeField]
	private RectTransform _swordLeftRect; //Field offset: 0x198
	[SerializeField]
	[Space]
	private List<Vector2> _swordsStartPos; //Field offset: 0x1A0
	[SerializeField]
	private List<Vector2> _swordsFinishPos; //Field offset: 0x1A8

	public WindowVictoryMiniGame() { }

	[CompilerGenerated]
	private IBaseWindow <ContinueClickHandler>g__OnShow|20_0() { }

	private void AnimationStage1() { }

	private void AnimationStage2() { }

	private void AnimationStage3() { }

	private void AnimationStage4() { }

	private void AnimationStage5() { }

	private void AnimationStage6() { }

	private void ContinueClickHandler() { }

	public virtual void OnBack() { }

	public virtual void OnCreate() { }

	protected virtual void OnOpen() { }

	protected virtual void PlayAnimation() { }

	private void ResetRibbon() { }

	protected virtual void ResetWindow() { }

}

