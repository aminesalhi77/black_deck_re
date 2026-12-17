namespace BlackDeck.UI;

[Nullable(0)]
[NullableContext(1)]
public class DisabledState
{
	private readonly Dictionary<Graphic, Color> _colors; //Field offset: 0x10

	public DisabledState() { }

	public void Reset() { }

	public void SetDisableState(Transform transform, bool isDisabledState, float intense = 0.66) { }

}

