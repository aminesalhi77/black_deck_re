namespace geniikw.DataRenderer2D;

[Nullable(0)]
[NullableContext(1)]
public class UILine : UIDataMesh, ISpline
{
	public Spline line; //Field offset: 0x120
	private IEnumerable<IMesh> m_Drawer; //Field offset: 0x1C8

	protected virtual IEnumerable<IMesh> DrawerFactory
	{
		 get { } //Length: 220
	}

	private override Spline geniikw.DataRenderer2D.ISpline.Line
	{
		private get { } //Length: 16
	}

	public UILine() { }

	public static UILine CreateLine(Transform parent = null) { }

	private override Spline geniikw.DataRenderer2D.ISpline.get_Line() { }

	protected virtual IEnumerable<IMesh> get_DrawerFactory() { }

	protected virtual void Start() { }

}

