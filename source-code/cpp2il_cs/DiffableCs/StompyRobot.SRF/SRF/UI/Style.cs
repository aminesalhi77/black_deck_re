namespace SRF.UI;

[Nullable(0)]
[NullableContext(1)]
public class Style
{
	public Color ActiveColor; //Field offset: 0x10
	public Color DisabledColor; //Field offset: 0x20
	public Color HoverColor; //Field offset: 0x30
	public Sprite Image; //Field offset: 0x40
	public Color NormalColor; //Field offset: 0x48

	public Style() { }

	public Style Copy() { }

	public void CopyFrom(Style style) { }

}

