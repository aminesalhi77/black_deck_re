namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class UpgradeParamEffect : BaseElement
{
	[SerializeField]
	private CanvasGroup effectCanvasGroup; //Field offset: 0x30
	[SerializeField]
	private Transform effectTransform; //Field offset: 0x38
	[SerializeField]
	[Space]
	private float firstActionDuration; //Field offset: 0x40
	[Header("Scale")]
	[SerializeField]
	private Vector3 maxScale; //Field offset: 0x44
	[SerializeField]
	private float defaultScaleDuration; //Field offset: 0x50
	[Header("Fade")]
	[SerializeField]
	private float fadeDelayDuration; //Field offset: 0x54
	[SerializeField]
	private float fadeOutDuration; //Field offset: 0x58
	private Sequence _effectSequence; //Field offset: 0x60

	public UpgradeParamEffect() { }

	public void PlayAnimation() { }

	private void ResetAnimation() { }

	public virtual void ResetElement() { }

}

