namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Primitives/UIGridRenderer")]
public class UIGridRenderer : UILineRenderer
{
	[SerializeField]
	private int m_GridColumns; //Field offset: 0x128
	[SerializeField]
	private int m_GridRows; //Field offset: 0x12C

	public int GridColumns
	{
		 get { } //Length: 8
		 set { } //Length: 36
	}

	public int GridRows
	{
		 get { } //Length: 8
		 set { } //Length: 36
	}

	public UIGridRenderer() { }

	public int get_GridColumns() { }

	public int get_GridRows() { }

	[NullableContext(1)]
	protected virtual void OnPopulateMesh(VertexHelper vh) { }

	public void set_GridColumns(int value) { }

	public void set_GridRows(int value) { }

}

