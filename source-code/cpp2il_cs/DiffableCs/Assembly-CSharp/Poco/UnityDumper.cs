namespace Poco;

public class UnityDumper : AbstractDumper
{

	public UnityDumper() { }

	[NullableContext(1)]
	public virtual AbstractNode getRoot() { }

}

