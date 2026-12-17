namespace System.Configuration;

[DefaultMember("Item")]
public class SettingsPropertyValueCollection : ICollection, IEnumerable, ICloneable
{

	public override int Count
	{
		 get { } //Length: 56
	}

	public override bool IsSynchronized
	{
		 get { } //Length: 56
	}

	public SettingsPropertyValue Item
	{
		 get { } //Length: 56
	}

	public override object SyncRoot
	{
		 get { } //Length: 56
	}

	public SettingsPropertyValueCollection() { }

	public void Add(SettingsPropertyValue property) { }

	public void Clear() { }

	public override object Clone() { }

	public override void CopyTo(Array array, int index) { }

	public override int get_Count() { }

	public override bool get_IsSynchronized() { }

	public SettingsPropertyValue get_Item(string name) { }

	public override object get_SyncRoot() { }

	public override IEnumerator GetEnumerator() { }

	public void Remove(string name) { }

	public void SetReadOnly() { }

}

