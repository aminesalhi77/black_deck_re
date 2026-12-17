namespace BlackDeck;

public class PerspectiveImage : Image
{
	[SerializeField]
	private float scale; //Field offset: 0x110

	public PerspectiveImage() { }

	[NullableContext(1)]
	protected virtual void OnPopulateMesh(VertexHelper vh) { }

}

