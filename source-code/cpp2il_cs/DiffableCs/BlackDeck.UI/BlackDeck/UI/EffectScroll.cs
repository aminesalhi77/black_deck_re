namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class EffectScroll : ScrollRect
{
	[SerializeField]
	private CanvasGroup arrowBegin; //Field offset: 0x130
	[SerializeField]
	private CanvasGroup arrowEnd; //Field offset: 0x138
	[SerializeField]
	private float effectDelta; //Field offset: 0x140

	public float EffectDelta
	{
		 get { } //Length: 8
	}

	public EffectScroll() { }

	private void Calc(float size, float normalizedPosition, int index) { }

	public float get_EffectDelta() { }

	public bool IsContentScrollable() { }

	protected virtual void LateUpdate() { }

	protected virtual void OnDisable() { }

	public void ResetScroll() { }

	public void SetEnableScroll(bool isEnableScroll, bool isCentred = true) { }

}

