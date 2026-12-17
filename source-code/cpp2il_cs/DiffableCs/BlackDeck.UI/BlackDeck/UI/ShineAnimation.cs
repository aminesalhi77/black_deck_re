namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class ShineAnimation : MonoBehaviour
{
	[SerializeField]
	private RectTransform shineMaskRect; //Field offset: 0x20
	[SerializeField]
	private RectTransform shineRect; //Field offset: 0x28
	[SerializeField]
	private List<Image> shineImages; //Field offset: 0x30
	private Sequence _sequence; //Field offset: 0x38
	private Sequence _shineSequence; //Field offset: 0x40
	private float _shineSpeed; //Field offset: 0x48

	public ShineAnimation() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void Shine() { }

}

