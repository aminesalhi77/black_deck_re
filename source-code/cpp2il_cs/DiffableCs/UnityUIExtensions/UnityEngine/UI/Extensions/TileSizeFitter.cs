namespace UnityEngine.UI.Extensions;

[AddComponentMenu("Layout/Extensions/Tile Size Fitter")]
[ExecuteInEditMode]
[RequireComponent(typeof(RectTransform))]
public class TileSizeFitter : UIBehaviour, ILayoutSelfController, ILayoutController
{
	[SerializeField]
	private Vector2 m_Border; //Field offset: 0x20
	[SerializeField]
	private Vector2 m_TileSize; //Field offset: 0x28
	[Nullable(1)]
	private RectTransform m_Rect; //Field offset: 0x30
	private DrivenRectTransformTracker m_Tracker; //Field offset: 0x38

	public Vector2 Border
	{
		 get { } //Length: 8
		 set { } //Length: 144
	}

	[Nullable(1)]
	private RectTransform rectTransform
	{
		[NullableContext(1)]
		private get { } //Length: 168
	}

	public Vector2 TileSize
	{
		 get { } //Length: 8
		 set { } //Length: 144
	}

	public TileSizeFitter() { }

	public Vector2 get_Border() { }

	[NullableContext(1)]
	private RectTransform get_rectTransform() { }

	public Vector2 get_TileSize() { }

	private Vector2 GetParentSize() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	protected virtual void OnRectTransformDimensionsChange() { }

	public void set_Border(Vector2 value) { }

	public void set_TileSize(Vector2 value) { }

	protected void SetDirty() { }

	public override void SetLayoutHorizontal() { }

	public override void SetLayoutVertical() { }

	private void UpdateRect() { }

}

