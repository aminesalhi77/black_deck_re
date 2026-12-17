namespace BlackDeck.UI;

[RequireComponent(typeof(Shadow))]
public class FixDirectionShadow : BaseElement
{
	[Nullable(1)]
	[SerializeField]
	private Shadow shadow; //Field offset: 0x30
	[SerializeField]
	[Space]
	private float _offsetX; //Field offset: 0x38
	[SerializeField]
	private float _offsetY; //Field offset: 0x3C
	private bool _isEnabled; //Field offset: 0x40

	public FixDirectionShadow() { }

	public void EnableShadow(bool isEnabled) { }

	public virtual void ResetElement() { }

	private void Update() { }

}

