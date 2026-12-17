using System.Collections.Generic;

namespace geniikw.DataRenderer2D;

public interface IJointBuilder
{
	IEnumerable<IMesh> Build(Spline.Triple triple);
}
