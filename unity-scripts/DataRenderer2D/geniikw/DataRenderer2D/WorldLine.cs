using System.Collections.Generic;

namespace geniikw.DataRenderer2D;

public class WorldLine : WorldDataMesh, ISpline
{
	public Spline line;

	public bool useUpdate;

	private IMeshDrawer m_builder;

	Spline ISpline.Line => default;

	protected override IEnumerable<IMesh> MeshFactory => null;

	protected override void Awake()
	{
	}
}
