namespace SRDebugger.UI.Other;

[ExecuteInEditMode]
[RequireComponent(typeof(RectTransform))]
public class SafeAreaSizer : UIBehaviour, ILayoutElement
{
	[FormerlySerializedAs("Edge")]
	[SerializeField]
	private Edge _edge; //Field offset: 0x20
	public float Scale; //Field offset: 0x24
	private float _height; //Field offset: 0x28
	private float _width; //Field offset: 0x2C

	public Edge Edge
	{
		 get { } //Length: 8
		 set { } //Length: 188
	}

	public override float flexibleHeight
	{
		 get { } //Length: 8
	}

	public override float flexibleWidth
	{
		 get { } //Length: 8
	}

	public override int layoutPriority
	{
		 get { } //Length: 8
	}

	public override float minHeight
	{
		 get { } //Length: 8
	}

	public override float minWidth
	{
		 get { } //Length: 8
	}

	public override float preferredHeight
	{
		 get { } //Length: 8
	}

	public override float preferredWidth
	{
		 get { } //Length: 8
	}

	public SafeAreaSizer() { }

	public override void CalculateLayoutInputHorizontal() { }

	public override void CalculateLayoutInputVertical() { }

	public Edge get_Edge() { }

	public override float get_flexibleHeight() { }

	public override float get_flexibleWidth() { }

	public override int get_layoutPriority() { }

	public override float get_minHeight() { }

	public override float get_minWidth() { }

	public override float get_preferredHeight() { }

	public override float get_preferredWidth() { }

	private void Refresh() { }

	public void set_Edge(Edge value) { }

}

