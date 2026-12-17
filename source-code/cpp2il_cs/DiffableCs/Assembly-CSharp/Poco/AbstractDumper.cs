namespace Poco;

[Nullable(0)]
[NullableContext(1)]
public class AbstractDumper : IDumper
{

	public AbstractDumper() { }

	public override Dictionary<String, Object> dumpHierarchy() { }

	public override Dictionary<String, Object> dumpHierarchy(bool onlyVisibleNode) { }

	private Dictionary<String, Object> dumpHierarchyImpl(AbstractNode node, bool onlyVisibleNode) { }

	public override List<Single> getPortSize() { }

	public override AbstractNode getRoot() { }

}

