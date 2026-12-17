namespace geniikw.DataRenderer2D;

[NullableContext(1)]
public interface ICapBuilder
{

	public IEnumerable<IMesh> Build(LinePair pair, bool isEnd) { }

}

