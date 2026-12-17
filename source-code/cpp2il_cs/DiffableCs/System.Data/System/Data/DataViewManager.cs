namespace System.Data;

public class DataViewManager : MarshalByValueComponent, IBindingList, IList, ICollection, IEnumerable, ITypedList
{
	private static NotSupportedException s_notSupported; //Field offset: 0x0
	private DataViewSettingCollection _dataViewSettingsCollection; //Field offset: 0x20
	private DataSet _dataSet; //Field offset: 0x28
	private DataViewManagerListItemTypeDescriptor _item; //Field offset: 0x30
	private bool _locked; //Field offset: 0x38
	internal int _nViews; //Field offset: 0x3C
	[CompilerGenerated]
	private ListChangedEventHandler ListChanged; //Field offset: 0x40

	public override event ListChangedEventHandler ListChanged
	{
		[CompilerGenerated]
		 add { } //Length: 156
		[CompilerGenerated]
		 remove { } //Length: 156
	}

	[DefaultValue(null)]
	public DataSet DataSet
	{
		 get { } //Length: 8
	}

	[DesignerSerializationVisibility(DesignerSerializationVisibility::Content (2))]
	public DataViewSettingCollection DataViewSettings
	{
		 get { } //Length: 8
	}

	private override int System.Collections.ICollection.Count
	{
		private get { } //Length: 8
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
		private get { } //Length: 8
		private set { } //Length: 40
	}

	private override bool System.ComponentModel.IBindingList.AllowEdit
	{
		private get { } //Length: 8
	}

	private override bool System.ComponentModel.IBindingList.AllowNew
	{
		private get { } //Length: 8
	}

	private override bool System.ComponentModel.IBindingList.AllowRemove
	{
		private get { } //Length: 8
	}

	private override bool System.ComponentModel.IBindingList.IsSorted
	{
		private get { } //Length: 64
	}

	private override ListSortDirection System.ComponentModel.IBindingList.SortDirection
	{
		private get { } //Length: 64
	}

	private override PropertyDescriptor System.ComponentModel.IBindingList.SortProperty
	{
		private get { } //Length: 64
	}

	private override bool System.ComponentModel.IBindingList.SupportsChangeNotification
	{
		private get { } //Length: 8
	}

	private override bool System.ComponentModel.IBindingList.SupportsSearching
	{
		private get { } //Length: 8
	}

	private override bool System.ComponentModel.IBindingList.SupportsSorting
	{
		private get { } //Length: 8
	}

	private static DataViewManager() { }

	internal DataViewManager(DataSet dataSet, bool locked) { }

	[CompilerGenerated]
	public override void add_ListChanged(ListChangedEventHandler value) { }

	public DataView CreateDataView(DataTable table) { }

	public DataSet get_DataSet() { }

	public DataViewSettingCollection get_DataViewSettings() { }

	protected override void OnListChanged(ListChangedEventArgs e) { }

	protected override void RelationCollectionChanged(object sender, CollectionChangeEventArgs e) { }

	[CompilerGenerated]
	public override void remove_ListChanged(ListChangedEventHandler value) { }

	private override void System.Collections.ICollection.CopyTo(Array array, int index) { }

	private override int System.Collections.ICollection.get_Count() { }

	private override bool System.Collections.ICollection.get_IsSynchronized() { }

	private override object System.Collections.ICollection.get_SyncRoot() { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	private override int System.Collections.IList.Add(object value) { }

	private override void System.Collections.IList.Clear() { }

	private override bool System.Collections.IList.Contains(object value) { }

	private override bool System.Collections.IList.get_IsFixedSize() { }

	private override bool System.Collections.IList.get_IsReadOnly() { }

	private override object System.Collections.IList.get_Item(int index) { }

	private override int System.Collections.IList.IndexOf(object value) { }

	private override void System.Collections.IList.Insert(int index, object value) { }

	private override void System.Collections.IList.Remove(object value) { }

	private override void System.Collections.IList.RemoveAt(int index) { }

	private override void System.Collections.IList.set_Item(int index, object value) { }

	private override void System.ComponentModel.IBindingList.AddIndex(PropertyDescriptor property) { }

	private override object System.ComponentModel.IBindingList.AddNew() { }

	private override void System.ComponentModel.IBindingList.ApplySort(PropertyDescriptor property, ListSortDirection direction) { }

	private override int System.ComponentModel.IBindingList.Find(PropertyDescriptor property, object key) { }

	private override bool System.ComponentModel.IBindingList.get_AllowEdit() { }

	private override bool System.ComponentModel.IBindingList.get_AllowNew() { }

	private override bool System.ComponentModel.IBindingList.get_AllowRemove() { }

	private override bool System.ComponentModel.IBindingList.get_IsSorted() { }

	private override ListSortDirection System.ComponentModel.IBindingList.get_SortDirection() { }

	private override PropertyDescriptor System.ComponentModel.IBindingList.get_SortProperty() { }

	private override bool System.ComponentModel.IBindingList.get_SupportsChangeNotification() { }

	private override bool System.ComponentModel.IBindingList.get_SupportsSearching() { }

	private override bool System.ComponentModel.IBindingList.get_SupportsSorting() { }

	private override void System.ComponentModel.IBindingList.RemoveIndex(PropertyDescriptor property) { }

	private override void System.ComponentModel.IBindingList.RemoveSort() { }

	private override PropertyDescriptorCollection System.ComponentModel.ITypedList.GetItemProperties(PropertyDescriptor[] listAccessors) { }

	private override string System.ComponentModel.ITypedList.GetListName(PropertyDescriptor[] listAccessors) { }

	protected override void TableCollectionChanged(object sender, CollectionChangeEventArgs e) { }

}

