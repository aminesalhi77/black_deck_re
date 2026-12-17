namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class UpgradeLabelPanel : BaseElement
{
	[SerializeField]
	private CanvasGroup canvasGroup; //Field offset: 0x30
	[SerializeField]
	[Space]
	private float firstActionDuration; //Field offset: 0x38
	[Header("Scale")]
	[SerializeField]
	private Vector3 maxScale; //Field offset: 0x3C
	[SerializeField]
	private float defaultScaleDuration; //Field offset: 0x48
	[Header("Fade")]
	[SerializeField]
	private float fadeDelayDuration; //Field offset: 0x4C
	[SerializeField]
	private float fadeOutDuration; //Field offset: 0x50
	[Header("Move")]
	[SerializeField]
	private float yEndPosition; //Field offset: 0x54
	[SerializeField]
	private float moveDuration; //Field offset: 0x58
	[CompilerGenerated]
	private bool <IsActiveAnimation>k__BackingField; //Field offset: 0x5C
	private Sequence _animationSequence; //Field offset: 0x60

	public private bool IsActiveAnimation
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 12
	}

	public UpgradeLabelPanel() { }

	[CompilerGenerated]
	public bool get_IsActiveAnimation() { }

	public void PlayAnimation() { }

	private void ResetAnimation() { }

	public virtual void ResetElement() { }

	[CompilerGenerated]
	private void set_IsActiveAnimation(bool value) { }

}

