namespace System.ComponentModel;

[DefaultMember("Item")]
public class ListSortDescriptionCollection : IList, ICollection, IEnumerable
{
	private ArrayList _sorts; //Field offset: 0x10

	public override int Count
	{
		 get { } //Length: 36
	}

	public ListSortDescription Item
	{
		 get { } //Length: 152
		 set { } //Length: 76
	}

	private override bool System.Collections.ICollection.IsSynchronized
	{
		private get { } //Length: 8
	}

	private override object System.Collections.ICollection.SyncRoot
	{
		private get { } //Length: 4
	}

	private override bool System.Collections.IList.IsFixedSize
	{
		private get { } //Length: 8
	}

	private override bool System.Collections.IList.IsReadOnly
	{
		private get { } //Length: 8
	}

	private override object System.Collections.IList.Item
	{
		private get { } //Length: 4
		private set { } //Length: 76
	}

	public ListSortDescriptionCollection() { }

	public ListSortDescriptionCollection(ListSortDescription[] sorts) { }

	public override bool Contains(object value) { }

	public override void CopyTo(Array array, int index) { }

	public override int get_Count() { }

	public ListSortDescription get_Item(int index) { }

	public override int IndexOf(object value) { }

	public void set_Item(int index, ListSortDescription value) { }

	private override bool System.Collections.ICollection.get_IsSynchronized() { }

	private override object System.Collections.ICollection.get_SyncRoot() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private override int System.Collections.IList.Add(object value) { }

	private override void System.Collections.IList.Clear() { }

	private override bool System.Collections.IList.get_IsFixedSize() { }

	private override bool System.Collections.IList.get_IsReadOnly() { }

	private override object System.Collections.IList.get_Item(int index) { }

	private override void System.Collections.IList.Insert(int index, object value) { }

	private override void System.Collections.IList.Remove(object value) { }

	private override void System.Collections.IList.RemoveAt(int index) { }

	private override void System.Collections.IList.set_Item(int index, object value) { }

}

