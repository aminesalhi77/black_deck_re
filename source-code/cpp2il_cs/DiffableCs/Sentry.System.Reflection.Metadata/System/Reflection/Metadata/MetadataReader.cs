namespace System.Reflection.Metadata;

[Nullable(0)]
[NullableContext(1)]
internal sealed class MetadataReader
{
	internal static readonly Byte[] WinRTPrefix; //Field offset: 0x0
	internal readonly NamespaceCache NamespaceCache; //Field offset: 0x10
	internal readonly MemoryBlock Block; //Field offset: 0x18
	internal readonly int WinMDMscorlibRef; //Field offset: 0x28
	private readonly object _memoryOwnerObj; //Field offset: 0x30
	private readonly MetadataReaderOptions _options; //Field offset: 0x38
	private readonly string _versionString; //Field offset: 0x40
	private readonly MetadataKind _metadataKind; //Field offset: 0x48
	private readonly MetadataStreamKind _metadataStreamKind; //Field offset: 0x4C
	private readonly DebugMetadataHeader _debugMetadataHeader; //Field offset: 0x50
	internal StringHeap StringHeap; //Field offset: 0x58
	internal BlobHeap BlobHeap; //Field offset: 0x70
	internal GuidHeap GuidHeap; //Field offset: 0x88
	internal UserStringHeap UserStringHeap; //Field offset: 0x98
	internal bool IsMinimalDelta; //Field offset: 0xA8
	private readonly TableMask _sortedTables; //Field offset: 0xB0
	internal Int32[] TableRowCounts; //Field offset: 0xB8
	internal ModuleTableReader ModuleTable; //Field offset: 0xC0
	internal TypeRefTableReader TypeRefTable; //Field offset: 0xF0
	internal TypeDefTableReader TypeDefTable; //Field offset: 0x118
	internal FieldPtrTableReader FieldPtrTable; //Field offset: 0x150
	internal FieldTableReader FieldTable; //Field offset: 0x170
	internal MethodPtrTableReader MethodPtrTable; //Field offset: 0x198
	internal MethodTableReader MethodDefTable; //Field offset: 0x1B8
	internal ParamPtrTableReader ParamPtrTable; //Field offset: 0x1F0
	internal ParamTableReader ParamTable; //Field offset: 0x210
	internal InterfaceImplTableReader InterfaceImplTable; //Field offset: 0x238
	internal MemberRefTableReader MemberRefTable; //Field offset: 0x260
	internal ConstantTableReader ConstantTable; //Field offset: 0x288
	internal CustomAttributeTableReader CustomAttributeTable; //Field offset: 0x2B0
	internal FieldMarshalTableReader FieldMarshalTable; //Field offset: 0x2E0
	internal DeclSecurityTableReader DeclSecurityTable; //Field offset: 0x308
	internal ClassLayoutTableReader ClassLayoutTable; //Field offset: 0x330
	internal FieldLayoutTableReader FieldLayoutTable; //Field offset: 0x358
	internal StandAloneSigTableReader StandAloneSigTable; //Field offset: 0x380
	internal EventMapTableReader EventMapTable; //Field offset: 0x3A0
	internal EventPtrTableReader EventPtrTable; //Field offset: 0x3C8
	internal EventTableReader EventTable; //Field offset: 0x3E8
	internal PropertyMapTableReader PropertyMapTable; //Field offset: 0x410
	internal PropertyPtrTableReader PropertyPtrTable; //Field offset: 0x438
	internal PropertyTableReader PropertyTable; //Field offset: 0x458
	internal MethodSemanticsTableReader MethodSemanticsTable; //Field offset: 0x480
	internal MethodImplTableReader MethodImplTable; //Field offset: 0x4A8
	internal ModuleRefTableReader ModuleRefTable; //Field offset: 0x4D0
	internal TypeSpecTableReader TypeSpecTable; //Field offset: 0x4F0
	internal ImplMapTableReader ImplMapTable; //Field offset: 0x510
	internal FieldRVATableReader FieldRvaTable; //Field offset: 0x540
	internal EnCLogTableReader EncLogTable; //Field offset: 0x568
	internal EnCMapTableReader EncMapTable; //Field offset: 0x588
	internal AssemblyTableReader AssemblyTable; //Field offset: 0x5A8
	internal AssemblyProcessorTableReader AssemblyProcessorTable; //Field offset: 0x5E8
	internal AssemblyOSTableReader AssemblyOSTable; //Field offset: 0x608
	internal AssemblyRefTableReader AssemblyRefTable; //Field offset: 0x630
	internal AssemblyRefProcessorTableReader AssemblyRefProcessorTable; //Field offset: 0x678
	internal AssemblyRefOSTableReader AssemblyRefOSTable; //Field offset: 0x6A0
	internal FileTableReader FileTable; //Field offset: 0x6D0
	internal ExportedTypeTableReader ExportedTypeTable; //Field offset: 0x6F8
	internal ManifestResourceTableReader ManifestResourceTable; //Field offset: 0x728
	internal NestedClassTableReader NestedClassTable; //Field offset: 0x758
	internal GenericParamTableReader GenericParamTable; //Field offset: 0x780
	internal MethodSpecTableReader MethodSpecTable; //Field offset: 0x7B0
	internal GenericParamConstraintTableReader GenericParamConstraintTable; //Field offset: 0x7D8
	internal DocumentTableReader DocumentTable; //Field offset: 0x800
	internal MethodDebugInformationTableReader MethodDebugInformationTable; //Field offset: 0x828
	internal LocalScopeTableReader LocalScopeTable; //Field offset: 0x848
	internal LocalVariableTableReader LocalVariableTable; //Field offset: 0x878
	internal LocalConstantTableReader LocalConstantTable; //Field offset: 0x8A0
	internal ImportScopeTableReader ImportScopeTable; //Field offset: 0x8C0
	internal StateMachineMethodTableReader StateMachineMethodTable; //Field offset: 0x8E0
	internal CustomDebugInformationTableReader CustomDebugInformationTable; //Field offset: 0x900
	[CompilerGenerated]
	private readonly MetadataStringDecoder <UTF8Decoder>k__BackingField; //Field offset: 0x928

	public MetadataReaderOptions Options
	{
		 get { } //Length: 8
	}

	public MetadataStringDecoder UTF8Decoder
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	private static MetadataReader() { }

	[NullableContext(2)]
	internal MetadataReader(Byte* metadata, int length, MetadataReaderOptions options, MetadataStringDecoder utf8Decoder, object memoryOwner) { }

	private static Int32[] CombineRowCounts(Int32[] local, Int32[] external, TableIndex firstLocalTableIndex) { }

	private int ComputeCodedTokenSize(int largeRowSize, Int32[] rowCounts, TableMask tablesReferenced) { }

	private int FindMscorlibAssemblyRefNoProjection() { }

	public MetadataReaderOptions get_Options() { }

	[CompilerGenerated]
	public MetadataStringDecoder get_UTF8Decoder() { }

	public Document GetDocument(DocumentHandle handle) { }

	private MetadataKind GetMetadataKind(string versionString) { }

	public MethodDebugInformation GetMethodDebugInformation(MethodDebugInformationHandle handle) { }

	private int GetReferenceSize(Int32[] rowCounts, TableIndex index) { }

	public string GetString(DocumentNameBlobHandle handle) { }

	private void InitializeStreamReaders(in MemoryBlock metadataRoot, StreamHeader[] streamHeaders, out MetadataStreamKind metadataStreamKind, out MemoryBlock metadataTableStream, out MemoryBlock standalonePdbStream) { }

	private void InitializeTableReaders(MemoryBlock metadataTablesMemoryBlock, HeapSizes heapSizes, Int32[] rowCounts, Int32[] externalRowCountsOpt) { }

	private bool IsDeclaredSorted(TableMask index) { }

	private void ReadMetadataHeader(ref BlobReader memReader, out string versionString) { }

	private void ReadMetadataTableHeader(ref BlobReader reader, out HeapSizes heapSizes, out Int32[] metadataTableRowCounts, out TableMask sortedTables) { }

	private static Int32[] ReadMetadataTableRowCounts(ref BlobReader memReader, ulong presentTableMask) { }

	internal static void ReadStandalonePortablePdbStream(MemoryBlock pdbStreamBlock, int pdbStreamOffset, out DebugMetadataHeader debugMetadataHeader, out Int32[] externalTableRowCounts) { }

	private StreamHeader[] ReadStreamHeaders(ref BlobReader memReader) { }

}

