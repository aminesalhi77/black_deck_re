namespace BlackDeck.UI;

public class StaticButton : ButtonController
{
	[SerializeField]
	[Space]
	private Color backgroundColor; //Field offset: 0xF0

	public virtual Color color
	{
		 get { } //Length: 12
		 set { } //Length: 24
	}

	public StaticButton() { }

	public virtual Color get_color() { }

	[NullableContext(1)]
	protected virtual void OnPopulateMesh(VertexHelper vh) { }

	public virtual void set_color(Color value) { }

}

