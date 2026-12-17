namespace System.ComponentModel;

[DefaultMember("Item")]
public sealed class EventHandlerList : IDisposable
{
	private sealed class ListEntry
	{
		internal ListEntry _next; //Field offset: 0x10
		internal object _key; //Field offset: 0x18
		internal Delegate _handler; //Field offset: 0x20

		public ListEntry(object key, Delegate handler, ListEntry next) { }

	}

	private ListEntry _head; //Field offset: 0x10
	private Component _parent; //Field offset: 0x18

	public Delegate Item
	{
		 get { } //Length: 96
		 set { } //Length: 164
	}

	internal EventHandlerList(Component parent) { }

	public EventHandlerList() { }

	public void AddHandler(object key, Delegate value) { }

	public void AddHandlers(EventHandlerList listToAddFrom) { }

	public override void Dispose() { }

	private ListEntry Find(object key) { }

	public Delegate get_Item(object key) { }

	public void RemoveHandler(object key, Delegate value) { }

	public void set_Item(object key, Delegate value) { }

}

