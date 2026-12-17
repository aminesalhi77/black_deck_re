namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class EffectFeaturedSummonTab : MonoBehaviour
{
	[SerializeField]
	private float duration; //Field offset: 0x20
	[SerializeField]
	private Image border; //Field offset: 0x28
	private Sequence _tween; //Field offset: 0x30

	public EffectFeaturedSummonTab() { }

	private void OnDisable() { }

	private void OnEnable() { }

}

