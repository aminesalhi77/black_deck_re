namespace UnityEngine.UI;

[Nullable(0)]
[NullableContext(1)]
public class CenterFixedImage : Image
{
	private const float UV_OFFSET = 0.001; //Field offset: 0x0
	[SerializeField]
	private float borderWidth; //Field offset: 0x110

	private Sprite ActiveSprite
	{
		private get { } //Length: 144
	}

	public CenterFixedImage() { }

	private void GenerateSpriteWithBorders(VertexHelper vh) { }

	private Sprite get_ActiveSprite() { }

	private Vector4 GetDrawingDimensions(bool shouldPreserveAspect) { }

	protected virtual void OnPopulateMesh(VertexHelper toFill) { }

	private void PreserveSpriteAspectRatio(ref Rect rect, Vector2 spriteSize) { }

}

