namespace System.Configuration;

[DefaultMember("Item")]
public class SettingsPropertyCollection : ICollection, IEnumerable, ICloneable
{

	public override int Count
	{
		 get { } //Length: 56
	}

	public override bool IsSynchronized
	{
		 get { } //Length: 56
	}

	public SettingsProperty Item
	{
		 get { } //Length: 56
	}

	public override object SyncRoot
	{
		 get { } //Length: 56
	}

	public SettingsPropertyCollection() { }

	public void Add(SettingsProperty property) { }

	public void Clear() { }

	public override object Clone() { }

	public override void CopyTo(Array array, int index) { }

	public override int get_Count() { }

	public override bool get_IsSynchronized() { }

	public SettingsProperty get_Item(string name) { }

	public override object get_SyncRoot() { }

	public override IEnumerator GetEnumerator() { }

	protected override void OnAdd(SettingsProperty property) { }

	protected override void OnAddComplete(SettingsProperty property) { }

	protected override void OnClear() { }

	protected override void OnClearComplete() { }

	protected override void OnRemove(SettingsProperty property) { }

	protected override void OnRemoveComplete(SettingsProperty property) { }

	public void Remove(string name) { }

	public void SetReadOnly() { }

}

