namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class AdResurrectEffect : BaseElement
{
	[SerializeField]
	private float rotation; //Field offset: 0x30
	[SerializeField]
	private float duration; //Field offset: 0x34
	[SerializeField]
	private Vector2 scale; //Field offset: 0x38
	[SerializeField]
	private Vector2 shineAlpha; //Field offset: 0x40
	[SerializeField]
	private Ease ease; //Field offset: 0x48
	[SerializeField]
	[Space]
	private float shineRotationDuration; //Field offset: 0x4C
	[SerializeField]
	[Space]
	private float cardChangeDuration; //Field offset: 0x50
	[SerializeField]
	private float cardChangeDelay; //Field offset: 0x54
	[SerializeField]
	[Space]
	private Image shineImg; //Field offset: 0x58
	[SerializeField]
	private Transform buttonTransform; //Field offset: 0x60
	[SerializeField]
	[Space]
	private DownloadImage cardTop; //Field offset: 0x68
	[SerializeField]
	private DownloadImage cardBottom; //Field offset: 0x70
	private Sequence _buttonTweenSequence; //Field offset: 0x78
	private Tween _shineRotationTween; //Field offset: 0x80
	private Sequence _cardTweenSequence; //Field offset: 0x88
	private String[] _cards; //Field offset: 0x90
	private int _cardId; //Field offset: 0x98

	public AdResurrectEffect() { }

	private int GetNextCardID() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public virtual void ResetElement() { }

	public void SetupCardVariants(String[] cards) { }

	private void UpdateBottomCard() { }

	private void UpdateTopCard() { }

}

