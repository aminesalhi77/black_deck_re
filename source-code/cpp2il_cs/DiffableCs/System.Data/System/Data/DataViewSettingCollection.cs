namespace System.Data;

[DefaultMember("Item")]
public class DataViewSettingCollection : ICollection, IEnumerable
{
	private sealed class DataViewSettingsEnumerator : IEnumerator
	{
		private DataViewSettingCollection _dataViewSettings; //Field offset: 0x10
		private IEnumerator _tableEnumerator; //Field offset: 0x18

		public override object Current
		{
			 get { } //Length: 272
		}

		public DataViewSettingsEnumerator(DataViewManager dvm) { }

		public override object get_Current() { }

		public override bool MoveNext() { }

		public override void Reset() { }

	}

	private readonly DataViewManager _dataViewManager; //Field offset: 0x10
	private readonly Hashtable _list; //Field offset: 0x18

	[Browsable(False)]
	public override int Count
	{
		 get { } //Length: 60
	}

	[Browsable(False)]
	public override bool IsSynchronized
	{
		 get { } //Length: 8
	}

	public override DataViewSetting Item
	{
		 get { } //Length: 248
		 set { } //Length: 176
	}

	[Browsable(False)]
	public override object SyncRoot
	{
		 get { } //Length: 4
	}

	internal DataViewSettingCollection(DataViewManager dataViewManager) { }

	public override void CopyTo(Array ar, int index) { }

	public override int get_Count() { }

	public override bool get_IsSynchronized() { }

	public override DataViewSetting get_Item(DataTable table) { }

	public override object get_SyncRoot() { }

	public override IEnumerator GetEnumerator() { }

	internal void Remove(DataTable table) { }

	public override void set_Item(DataTable table, DataViewSetting value) { }

}

