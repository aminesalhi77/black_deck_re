namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
public class WindowDefeatMiniGame : AnimationBaseWindow<WindowDataDefeatMiniGame>
{
	private const float RIBBON_TARGET_POSITION_Y = 300; //Field offset: 0x0
	[Header("Main")]
	[SerializeField]
	private CanvasGroup _background; //Field offset: 0x130
	[SerializeField]
	[Space]
	private DefaultButton _closeButton; //Field offset: 0x138
	[SerializeField]
	private DefaultButton _replayButton; //Field offset: 0x140
	[SerializeField]
	private CanvasGroup _replayButtonCanvas; //Field offset: 0x148
	[Header("Ribbon")]
	[SerializeField]
	private RectTransform _ribbonRect; //Field offset: 0x150
	[SerializeField]
	private TMP_Text _ribbonText; //Field offset: 0x158
	[SerializeField]
	private Image _ribbonShadow; //Field offset: 0x160
	[SerializeField]
	private Image _ribbonLine; //Field offset: 0x168
	[SerializeField]
	private CanvasGroup _ribbonFX; //Field offset: 0x170
	[SerializeField]
	private AnimationCurve _animationCurve; //Field offset: 0x178
	[SerializeField]
	private RectTransform _penaltyIconRect; //Field offset: 0x180

	public virtual WindowType WindowType
	{
		 get { } //Length: 8
	}

	public WindowDefeatMiniGame() { }

	[CompilerGenerated]
	private IBaseWindow <CloseClickHandler>g__OnShow|17_0() { }

	private void AnimationStage1() { }

	private void AnimationStage2() { }

	private void AnimationStage3() { }

	private void AnimationStage4() { }

	private void CloseClickHandler() { }

	public virtual WindowType get_WindowType() { }

	public virtual void OnBack() { }

	public virtual void OnCreate() { }

	protected virtual void PlayAnimation() { }

	private void ReplayClickHandler() { }

	private void ResetRibbon() { }

	protected virtual void ResetWindow() { }

	public virtual void Show(bool animated = true, bool noUseTimeScale = false) { }

}

