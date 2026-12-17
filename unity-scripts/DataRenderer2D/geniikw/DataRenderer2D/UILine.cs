using System.Collections.Generic;
using UnityEngine;

namespace geniikw.DataRenderer2D;

public class UILine : UIDataMesh, ISpline
{
	public Spline line;

	private IEnumerable<IMesh> m_Drawer;

	Spline ISpline.Line => default;

	protected override IEnumerable<IMesh> DrawerFactory => null;

	protected override void Start()
	{
	}

	public static UILine CreateLine(Transform parent = null)
	{
		return null;
	}
}
