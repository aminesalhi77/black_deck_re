using System.Collections.Generic;

namespace geniikw.DataRenderer2D;

public interface IBezierBuilder
{
	IEnumerable<IMesh> Build(Spline.LinePair pair);
}
