namespace geniikw.DataRenderer2D;

[Nullable(0)]
[NullableContext(1)]
public class WorldLine : WorldDataMesh, ISpline
{
	public Spline line; //Field offset: 0x68
	public bool useUpdate; //Field offset: 0x110
	private IMeshDrawer m_builder; //Field offset: 0x118

	private override Spline geniikw.DataRenderer2D.ISpline.Line
	{
		private get { } //Length: 16
	}

	protected virtual IEnumerable<IMesh> MeshFactory
	{
		 get { } //Length: 208
	}

	public WorldLine() { }

	protected virtual void Awake() { }

	private override Spline geniikw.DataRenderer2D.ISpline.get_Line() { }

	protected virtual IEnumerable<IMesh> get_MeshFactory() { }

}

