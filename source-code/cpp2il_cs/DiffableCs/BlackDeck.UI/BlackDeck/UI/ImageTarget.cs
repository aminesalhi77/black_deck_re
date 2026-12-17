namespace BlackDeck.UI;

[RequireComponent(typeof(CanvasRenderer))]
public class ImageTarget : Graphic
{

	public ImageTarget() { }

	[NullableContext(1)]
	protected virtual void OnPopulateMesh(VertexHelper vh) { }

	public virtual void SetMaterialDirty() { }

	public virtual void SetVerticesDirty() { }

}

