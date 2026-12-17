namespace SRDebugger.Internal;

[Nullable(0)]
[NullableContext(1)]
[Service(typeof(InternalOptionsRegistry))]
public sealed class InternalOptionsRegistry
{
	private List<Object> _registeredContainers; //Field offset: 0x10
	private Action<Object> _handler; //Field offset: 0x18

	public InternalOptionsRegistry() { }

	public void AddOptionContainer(object obj) { }

	public void SetHandler(Action<Object> action) { }

}

