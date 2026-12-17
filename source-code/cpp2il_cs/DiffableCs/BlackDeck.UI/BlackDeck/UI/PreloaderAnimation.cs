namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class PreloaderAnimation : BaseElement
{
	[SerializeField]
	private Image image; //Field offset: 0x30
	[SerializeField]
	private List<Sprite> sprites; //Field offset: 0x38
	[SerializeField]
	[Space]
	private float waitTime; //Field offset: 0x40
	[SerializeField]
	private float delayTime; //Field offset: 0x44
	[SerializeField]
	[Space]
	private bool play; //Field offset: 0x48
	[SerializeField]
	private bool randomStart; //Field offset: 0x49
	[SerializeField]
	[Space]
	private bool unscaledTime; //Field offset: 0x4A
	private float _timer; //Field offset: 0x4C
	private float _timerDelay; //Field offset: 0x50
	private int _number; //Field offset: 0x54

	public PreloaderAnimation() { }

	private void NextSprite() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void Play() { }

	public virtual void ResetElement() { }

	private void SetSprite(Sprite sprite) { }

	private void Setup() { }

	public void Stop() { }

	private float TargetTime() { }

	private void Update() { }

}

