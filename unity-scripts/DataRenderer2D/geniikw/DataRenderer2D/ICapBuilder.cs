using System.Collections.Generic;

namespace geniikw.DataRenderer2D;

public interface ICapBuilder
{
	IEnumerable<IMesh> Build(Spline.LinePair pair, bool isEnd);
}
