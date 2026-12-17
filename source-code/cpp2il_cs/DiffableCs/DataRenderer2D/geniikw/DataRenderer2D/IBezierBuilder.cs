namespace geniikw.DataRenderer2D;

[NullableContext(1)]
public interface IBezierBuilder
{

	public IEnumerable<IMesh> Build(LinePair pair) { }

}

