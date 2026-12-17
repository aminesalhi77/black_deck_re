namespace Poco;

[Nullable(0)]
[NullableContext(1)]
public class RootNode : AbstractNode
{
	private List<AbstractNode> children; //Field offset: 0x18

	public RootNode() { }

	public virtual List<AbstractNode> getChildren() { }

}

