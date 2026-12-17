namespace System.ComponentModel;

public sealed class TypeDescriptor
{
	private sealed class AttributeFilterCacheItem
	{
		private Attribute[] _filter; //Field offset: 0x10
		internal ICollection FilteredMembers; //Field offset: 0x18

		internal AttributeFilterCacheItem(Attribute[] filter, ICollection filteredMembers) { }

		internal bool IsValid(Attribute[] filter) { }

	}

	private sealed class AttributeProvider : TypeDescriptionProvider
	{
		private class AttributeTypeDescriptor : CustomTypeDescriptor
		{
			private Attribute[] _attributeArray; //Field offset: 0x18

			internal AttributeTypeDescriptor(Attribute[] attrs, ICustomTypeDescriptor parent) { }

			public virtual AttributeCollection GetAttributes() { }

		}

		private Attribute[] _attrs; //Field offset: 0x20

		internal AttributeProvider(TypeDescriptionProvider existingProvider, Attribute[] attrs) { }

		public virtual ICustomTypeDescriptor GetTypeDescriptor(Type objectType, object instance) { }

	}

	private sealed class ComNativeDescriptionProvider : TypeDescriptionProvider
	{
		private sealed class ComNativeTypeDescriptor : ICustomTypeDescriptor
		{
			private IComNativeDescriptorHandler _handler; //Field offset: 0x10
			private object _instance; //Field offset: 0x18

			internal ComNativeTypeDescriptor(IComNativeDescriptorHandler handler, object instance) { }

			private override AttributeCollection System.ComponentModel.ICustomTypeDescriptor.GetAttributes() { }

			private override string System.ComponentModel.ICustomTypeDescriptor.GetClassName() { }

			private override string System.ComponentModel.ICustomTypeDescriptor.GetComponentName() { }

			private override TypeConverter System.ComponentModel.ICustomTypeDescriptor.GetConverter() { }

			private override EventDescriptor System.ComponentModel.ICustomTypeDescriptor.GetDefaultEvent() { }

			private override PropertyDescriptor System.ComponentModel.ICustomTypeDescriptor.GetDefaultProperty() { }

			private override object System.ComponentModel.ICustomTypeDescriptor.GetEditor(Type editorBaseType) { }

			private override EventDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetEvents() { }

			private override EventDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetEvents(Attribute[] attributes) { }

			private override PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties() { }

			private override PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties(Attribute[] attributes) { }

			private override object System.ComponentModel.ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd) { }

		}

		private IComNativeDescriptorHandler _handler; //Field offset: 0x20

		internal IComNativeDescriptorHandler Handler
		{
			internal get { } //Length: 8
			internal set { } //Length: 8
		}

		internal ComNativeDescriptionProvider(IComNativeDescriptorHandler handler) { }

		internal IComNativeDescriptorHandler get_Handler() { }

		public virtual ICustomTypeDescriptor GetTypeDescriptor(Type objectType, object instance) { }

		internal void set_Handler(IComNativeDescriptorHandler value) { }

	}

	private sealed class FilterCacheItem
	{
		private ITypeDescriptorFilterService _filterService; //Field offset: 0x10
		internal ICollection FilteredMembers; //Field offset: 0x18

		internal FilterCacheItem(ITypeDescriptorFilterService filterService, ICollection filteredMembers) { }

		internal bool IsValid(ITypeDescriptorFilterService filterService) { }

	}

	private interface IUnimplemented
	{

	}

	private sealed class MemberDescriptorComparer : IComparer
	{
		public static readonly MemberDescriptorComparer Instance; //Field offset: 0x0

		private static MemberDescriptorComparer() { }

		public MemberDescriptorComparer() { }

		public override int Compare(object left, object right) { }

	}

	private sealed class MergedTypeDescriptor : ICustomTypeDescriptor
	{
		private ICustomTypeDescriptor _primary; //Field offset: 0x10
		private ICustomTypeDescriptor _secondary; //Field offset: 0x18

		internal MergedTypeDescriptor(ICustomTypeDescriptor primary, ICustomTypeDescriptor secondary) { }

		private override AttributeCollection System.ComponentModel.ICustomTypeDescriptor.GetAttributes() { }

		private override string System.ComponentModel.ICustomTypeDescriptor.GetClassName() { }

		private override string System.ComponentModel.ICustomTypeDescriptor.GetComponentName() { }

		private override TypeConverter System.ComponentModel.ICustomTypeDescriptor.GetConverter() { }

		private override EventDescriptor System.ComponentModel.ICustomTypeDescriptor.GetDefaultEvent() { }

		private override PropertyDescriptor System.ComponentModel.ICustomTypeDescriptor.GetDefaultProperty() { }

		private override object System.ComponentModel.ICustomTypeDescriptor.GetEditor(Type editorBaseType) { }

		private override EventDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetEvents() { }

		private override EventDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetEvents(Attribute[] attributes) { }

		private override PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties() { }

		private override PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties(Attribute[] attributes) { }

		private override object System.ComponentModel.ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd) { }

	}

	private sealed class TypeDescriptionNode : TypeDescriptionProvider
	{
		private struct DefaultExtendedTypeDescriptor : ICustomTypeDescriptor
		{
			private TypeDescriptionNode _node; //Field offset: 0x0
			private object _instance; //Field offset: 0x8

			internal DefaultExtendedTypeDescriptor(TypeDescriptionNode node, object instance) { }

			private override AttributeCollection System.ComponentModel.ICustomTypeDescriptor.GetAttributes() { }

			private override string System.ComponentModel.ICustomTypeDescriptor.GetClassName() { }

			private override string System.ComponentModel.ICustomTypeDescriptor.GetComponentName() { }

			private override TypeConverter System.ComponentModel.ICustomTypeDescriptor.GetConverter() { }

			private override EventDescriptor System.ComponentModel.ICustomTypeDescriptor.GetDefaultEvent() { }

			private override PropertyDescriptor System.ComponentModel.ICustomTypeDescriptor.GetDefaultProperty() { }

			private override object System.ComponentModel.ICustomTypeDescriptor.GetEditor(Type editorBaseType) { }

			private override EventDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetEvents() { }

			private override EventDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetEvents(Attribute[] attributes) { }

			private override PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties() { }

			private override PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties(Attribute[] attributes) { }

			private override object System.ComponentModel.ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd) { }

		}

		private struct DefaultTypeDescriptor : ICustomTypeDescriptor
		{
			private TypeDescriptionNode _node; //Field offset: 0x0
			private Type _objectType; //Field offset: 0x8
			private object _instance; //Field offset: 0x10

			internal DefaultTypeDescriptor(TypeDescriptionNode node, Type objectType, object instance) { }

			private override AttributeCollection System.ComponentModel.ICustomTypeDescriptor.GetAttributes() { }

			private override string System.ComponentModel.ICustomTypeDescriptor.GetClassName() { }

			private override string System.ComponentModel.ICustomTypeDescriptor.GetComponentName() { }

			private override TypeConverter System.ComponentModel.ICustomTypeDescriptor.GetConverter() { }

			private override EventDescriptor System.ComponentModel.ICustomTypeDescriptor.GetDefaultEvent() { }

			private override PropertyDescriptor System.ComponentModel.ICustomTypeDescriptor.GetDefaultProperty() { }

			private override object System.ComponentModel.ICustomTypeDescriptor.GetEditor(Type editorBaseType) { }

			private override EventDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetEvents() { }

			private override EventDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetEvents(Attribute[] attributes) { }

			private override PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties() { }

			private override PropertyDescriptorCollection System.ComponentModel.ICustomTypeDescriptor.GetProperties(Attribute[] attributes) { }

			private override object System.ComponentModel.ICustomTypeDescriptor.GetPropertyOwner(PropertyDescriptor pd) { }

		}

		internal TypeDescriptionNode Next; //Field offset: 0x20
		internal TypeDescriptionProvider Provider; //Field offset: 0x28

		internal TypeDescriptionNode(TypeDescriptionProvider provider) { }

		public virtual object CreateInstance(IServiceProvider provider, Type objectType, Type[] argTypes, Object[] args) { }

		public virtual IDictionary GetCache(object instance) { }

		public virtual ICustomTypeDescriptor GetExtendedTypeDescriptor(object instance) { }

		protected private virtual IExtenderProvider[] GetExtenderProviders(object instance) { }

		public virtual string GetFullComponentName(object component) { }

		public virtual Type GetReflectionType(Type objectType, object instance) { }

		public virtual Type GetRuntimeType(Type objectType) { }

		public virtual ICustomTypeDescriptor GetTypeDescriptor(Type objectType, object instance) { }

		public virtual bool IsSupportedType(Type type) { }

	}

	[TypeDescriptionProvider("System.Windows.Forms.ComponentModel.Com2Interop.ComNativeDescriptor, System.Windows.Forms, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089")]
	private sealed class TypeDescriptorComObject
	{

		public TypeDescriptorComObject() { }

	}

	private sealed class TypeDescriptorInterface
	{

		public TypeDescriptorInterface() { }

	}

	private static WeakHashtable _providerTable; //Field offset: 0x0
	private const int PIPELINE_ATTRIBUTES = 0; //Field offset: 0x0
	private const int PIPELINE_PROPERTIES = 1; //Field offset: 0x0
	private const int PIPELINE_EVENTS = 2; //Field offset: 0x0
	private static Hashtable _providerTypeTable; //Field offset: 0x8
	private static Hashtable _defaultProviders; //Field offset: 0x10
	private static WeakHashtable _associationTable; //Field offset: 0x18
	private static int _metadataVersion; //Field offset: 0x20
	private static int _collisionIndex; //Field offset: 0x24
	private static BooleanSwitch TraceDescriptor; //Field offset: 0x28
	private static readonly Guid[] _pipelineInitializeKeys; //Field offset: 0x30
	private static readonly Guid[] _pipelineMergeKeys; //Field offset: 0x38
	private static readonly Guid[] _pipelineFilterKeys; //Field offset: 0x40
	private static readonly Guid[] _pipelineAttributeFilterKeys; //Field offset: 0x48
	private static object _internalSyncObject; //Field offset: 0x50
	[CompilerGenerated]
	private static RefreshEventHandler Refreshed; //Field offset: 0x58

	public static event RefreshEventHandler Refreshed
	{
		[CompilerGenerated]
		 add { } //Length: 220
		[CompilerGenerated]
		 remove { } //Length: 220
	}

	[Obsolete("This property has been deprecated.  Use a type description provider to supply type information for COM types instead.  http://go.microsoft.com/fwlink/?linkid=14202")]
	public static IComNativeDescriptorHandler ComNativeDescriptorHandler
	{
		 get { } //Length: 196
		 set { } //Length: 232
	}

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	public static Type ComObjectType
	{
		 get { } //Length: 108
	}

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	public static Type InterfaceType
	{
		 get { } //Length: 108
	}

	internal static int MetadataVersion
	{
		internal get { } //Length: 88
	}

	private static TypeDescriptor() { }

	private TypeDescriptor() { }

	[CompilerGenerated]
	public static void add_Refreshed(RefreshEventHandler value) { }

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	public static TypeDescriptionProvider AddAttributes(Type type, Attribute[] attributes) { }

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	public static TypeDescriptionProvider AddAttributes(object instance, Attribute[] attributes) { }

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	public static void AddEditorTable(Type editorBaseType, Hashtable table) { }

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	public static void AddProvider(TypeDescriptionProvider provider, object instance) { }

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	public static void AddProvider(TypeDescriptionProvider provider, Type type) { }

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	public static void AddProviderTransparent(TypeDescriptionProvider provider, object instance) { }

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	public static void AddProviderTransparent(TypeDescriptionProvider provider, Type type) { }

	private static void CheckDefaultProvider(Type type) { }

	private static object ConvertFromInvariantString(Type type, string stringValue) { }

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	public static void CreateAssociation(object primary, object secondary) { }

	public static IDesigner CreateDesigner(IComponent component, Type designerBaseType) { }

	public static EventDescriptor CreateEvent(Type componentType, string name, Type type, Attribute[] attributes) { }

	public static EventDescriptor CreateEvent(Type componentType, EventDescriptor oldEventDescriptor, Attribute[] attributes) { }

	public static object CreateInstance(IServiceProvider provider, Type objectType, Type[] argTypes, Object[] args) { }

	public static PropertyDescriptor CreateProperty(Type componentType, string name, Type type, Attribute[] attributes) { }

	public static PropertyDescriptor CreateProperty(Type componentType, PropertyDescriptor oldPropertyDescriptor, Attribute[] attributes) { }

	[Conditional("DEBUG")]
	private static void DebugValidate(AttributeCollection attributes, object instance, bool noCustomTypeDesc) { }

	[Conditional("DEBUG")]
	private static void DebugValidate(EventDescriptorCollection events, object instance, Attribute[] attributes, bool noCustomTypeDesc) { }

	[Conditional("DEBUG")]
	private static void DebugValidate(AttributeCollection attributes, AttributeCollection debugAttributes) { }

	[Conditional("DEBUG")]
	private static void DebugValidate(AttributeCollection attributes, Type type) { }

	[Conditional("DEBUG")]
	private static void DebugValidate(TypeConverter converter, Type type) { }

	[Conditional("DEBUG")]
	private static void DebugValidate(TypeConverter converter, object instance, bool noCustomTypeDesc) { }

	[Conditional("DEBUG")]
	private static void DebugValidate(PropertyDescriptorCollection properties, Type type, Attribute[] attributes) { }

	[Conditional("DEBUG")]
	private static void DebugValidate(PropertyDescriptorCollection properties, object instance, Attribute[] attributes, bool noCustomTypeDesc) { }

	[Conditional("DEBUG")]
	private static void DebugValidate(Type type, AttributeCollection attributes, AttributeCollection debugAttributes) { }

	[Conditional("DEBUG")]
	private static void DebugValidate(EventDescriptorCollection events, Type type, Attribute[] attributes) { }

	private static ArrayList FilterMembers(IList members, Attribute[] attributes) { }

	public static IComNativeDescriptorHandler get_ComNativeDescriptorHandler() { }

	public static Type get_ComObjectType() { }

	public static Type get_InterfaceType() { }

	internal static int get_MetadataVersion() { }

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	public static object GetAssociation(Type type, object primary) { }

	public static AttributeCollection GetAttributes(Type componentType) { }

	public static AttributeCollection GetAttributes(object component) { }

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	public static AttributeCollection GetAttributes(object component, bool noCustomTypeDesc) { }

	internal static IDictionary GetCache(object instance) { }

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	public static string GetClassName(object component, bool noCustomTypeDesc) { }

	public static string GetClassName(object component) { }

	public static string GetClassName(Type componentType) { }

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	public static string GetComponentName(object component, bool noCustomTypeDesc) { }

	public static string GetComponentName(object component) { }

	public static TypeConverter GetConverter(object component) { }

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	public static TypeConverter GetConverter(object component, bool noCustomTypeDesc) { }

	public static TypeConverter GetConverter(Type type) { }

	public static EventDescriptor GetDefaultEvent(object component) { }

	public static EventDescriptor GetDefaultEvent(Type componentType) { }

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	public static EventDescriptor GetDefaultEvent(object component, bool noCustomTypeDesc) { }

	public static PropertyDescriptor GetDefaultProperty(Type componentType) { }

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	public static PropertyDescriptor GetDefaultProperty(object component, bool noCustomTypeDesc) { }

	public static PropertyDescriptor GetDefaultProperty(object component) { }

	internal static ICustomTypeDescriptor GetDescriptor(object component, bool noCustomTypeDesc) { }

	internal static ICustomTypeDescriptor GetDescriptor(Type type, string typeName) { }

	public static object GetEditor(object component, Type editorBaseType) { }

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	public static object GetEditor(object component, Type editorBaseType, bool noCustomTypeDesc) { }

	public static object GetEditor(Type type, Type editorBaseType) { }

	public static EventDescriptorCollection GetEvents(object component, Attribute[] attributes) { }

	public static EventDescriptorCollection GetEvents(Type componentType) { }

	public static EventDescriptorCollection GetEvents(Type componentType, Attribute[] attributes) { }

	public static EventDescriptorCollection GetEvents(object component) { }

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	public static EventDescriptorCollection GetEvents(object component, bool noCustomTypeDesc) { }

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	public static EventDescriptorCollection GetEvents(object component, Attribute[] attributes, bool noCustomTypeDesc) { }

	internal static ICustomTypeDescriptor GetExtendedDescriptor(object component) { }

	private static string GetExtenderCollisionSuffix(MemberDescriptor member) { }

	public static string GetFullComponentName(object component) { }

	private static Type GetNodeForBaseType(Type searchType) { }

	public static PropertyDescriptorCollection GetProperties(object component, Attribute[] attributes, bool noCustomTypeDesc) { }

	public static PropertyDescriptorCollection GetProperties(Type componentType) { }

	public static PropertyDescriptorCollection GetProperties(Type componentType, Attribute[] attributes) { }

	public static PropertyDescriptorCollection GetProperties(object component) { }

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	public static PropertyDescriptorCollection GetProperties(object component, bool noCustomTypeDesc) { }

	public static PropertyDescriptorCollection GetProperties(object component, Attribute[] attributes) { }

	private static PropertyDescriptorCollection GetPropertiesImpl(object component, Attribute[] attributes, bool noCustomTypeDesc, bool noAttributes) { }

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	public static TypeDescriptionProvider GetProvider(Type type) { }

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	public static TypeDescriptionProvider GetProvider(object instance) { }

	internal static TypeDescriptionProvider GetProviderRecursive(Type type) { }

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	public static Type GetReflectionType(Type type) { }

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	public static Type GetReflectionType(object instance) { }

	private static TypeDescriptionNode NodeFor(Type type) { }

	private static TypeDescriptionNode NodeFor(Type type, bool createDelegator) { }

	private static TypeDescriptionNode NodeFor(object instance) { }

	private static TypeDescriptionNode NodeFor(object instance, bool createDelegator) { }

	private static void NodeRemove(object key, TypeDescriptionProvider provider) { }

	private static ICollection PipelineAttributeFilter(int pipelineType, ICollection members, Attribute[] filter, object instance, IDictionary cache) { }

	private static ICollection PipelineFilter(int pipelineType, ICollection members, object instance, IDictionary cache) { }

	private static ICollection PipelineInitialize(int pipelineType, ICollection members, IDictionary cache) { }

	private static ICollection PipelineMerge(int pipelineType, ICollection primary, ICollection secondary, object instance, IDictionary cache) { }

	private static void RaiseRefresh(object component) { }

	private static void RaiseRefresh(Type type) { }

	public static void Refresh(Assembly assembly) { }

	public static void Refresh(object component) { }

	private static void Refresh(object component, bool refreshReflectionProvider) { }

	public static void Refresh(Type type) { }

	public static void Refresh(Module module) { }

	[CompilerGenerated]
	public static void remove_Refreshed(RefreshEventHandler value) { }

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	public static void RemoveAssociation(object primary, object secondary) { }

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	public static void RemoveAssociations(object primary) { }

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	public static void RemoveProvider(TypeDescriptionProvider provider, Type type) { }

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	public static void RemoveProvider(TypeDescriptionProvider provider, object instance) { }

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	public static void RemoveProviderTransparent(TypeDescriptionProvider provider, Type type) { }

	[EditorBrowsable(EditorBrowsableState::Advanced (2))]
	public static void RemoveProviderTransparent(TypeDescriptionProvider provider, object instance) { }

	public static void set_ComNativeDescriptorHandler(IComNativeDescriptorHandler value) { }

	private static bool ShouldHideMember(MemberDescriptor member, Attribute attribute) { }

	public static void SortDescriptorArray(IList infos) { }

	[Conditional("DEBUG")]
	internal static void Trace(string message, Object[] args) { }

}

