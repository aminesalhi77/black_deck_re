using System.Collections.Generic;

namespace geniikw.DataRenderer2D;

public interface IMeshDrawer
{
	IEnumerable<IMesh> Draw();
}
