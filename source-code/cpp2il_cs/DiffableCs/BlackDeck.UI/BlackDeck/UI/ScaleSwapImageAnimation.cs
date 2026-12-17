namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ScaleSwapImageAnimation : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		[Nullable(0)]
		public Action action; //Field offset: 0x10
		[Nullable(0)]
		public Action onComplete; //Field offset: 0x18
		[Nullable(0)]
		public ScaleSwapImageAnimation <>4__this; //Field offset: 0x20
		public float finishScale; //Field offset: 0x28
		public float animationTime; //Field offset: 0x2C

		public <>c__DisplayClass11_0() { }

		internal void <Animation>g__Action|0() { }

	}

	[SerializeField]
	private Sprite activeImage; //Field offset: 0x20
	[SerializeField]
	private Sprite inactiveImage; //Field offset: 0x28
	private Image _image; //Field offset: 0x30
	private RectTransform _rect; //Field offset: 0x38
	private Tween _scaleAnimation; //Field offset: 0x40

	public ScaleSwapImageAnimation() { }

	private void Animation(float animationTime, float delay, Action action, float startScale, float finishScale, Action onComplete) { }

	private void Awake() { }

	public void ResetElement() { }

	public void SetActive(float animationTime, float delay, Action onComplete) { }

	public void SetActive() { }

	public void SetInactive(float animationTime, float delay, Action onComplete) { }

	public void SetInactive() { }

	public void SetState(bool state) { }

}

