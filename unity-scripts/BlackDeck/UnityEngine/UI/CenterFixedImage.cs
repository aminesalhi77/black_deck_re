namespace UnityEngine.UI;

public class CenterFixedImage : Image
{
	[SerializeField]
	private float borderWidth;

	private const float UV_OFFSET = 0.001f;

	private Sprite ActiveSprite => null;

	protected override void OnPopulateMesh(VertexHelper toFill)
	{
	}

	private void GenerateSpriteWithBorders(VertexHelper vh)
	{
	}

	private Vector4 GetDrawingDimensions(bool shouldPreserveAspect)
	{
		return default;
	}

	private void PreserveSpriteAspectRatio(ref Rect rect, Vector2 spriteSize)
	{
	}
}
