using System.Reflection.Internal;
using System.Reflection.Metadata.Ecma335;

namespace System.Reflection.Metadata;

internal sealed class MetadataReader
{
	internal readonly NamespaceCache NamespaceCache;

	internal readonly MemoryBlock Block;

	internal readonly int WinMDMscorlibRef;

	private readonly object _memoryOwnerObj;

	private readonly MetadataReaderOptions _options;

	private readonly string _versionString;

	private readonly MetadataKind _metadataKind;

	private readonly MetadataStreamKind _metadataStreamKind;

	private readonly DebugMetadataHeader _debugMetadataHeader;

	internal StringHeap StringHeap;

	internal BlobHeap BlobHeap;

	internal GuidHeap GuidHeap;

	internal UserStringHeap UserStringHeap;

	internal bool IsMinimalDelta;

	private readonly TableMask _sortedTables;

	internal int[] TableRowCounts;

	internal ModuleTableReader ModuleTable;

	internal TypeRefTableReader TypeRefTable;

	internal TypeDefTableReader TypeDefTable;

	internal FieldPtrTableReader FieldPtrTable;

	internal FieldTableReader FieldTable;

	internal MethodPtrTableReader MethodPtrTable;

	internal MethodTableReader MethodDefTable;

	internal ParamPtrTableReader ParamPtrTable;

	internal ParamTableReader ParamTable;

	internal InterfaceImplTableReader InterfaceImplTable;

	internal MemberRefTableReader MemberRefTable;

	internal ConstantTableReader ConstantTable;

	internal CustomAttributeTableReader CustomAttributeTable;

	internal FieldMarshalTableReader FieldMarshalTable;

	internal DeclSecurityTableReader DeclSecurityTable;

	internal ClassLayoutTableReader ClassLayoutTable;

	internal FieldLayoutTableReader FieldLayoutTable;

	internal StandAloneSigTableReader StandAloneSigTable;

	internal EventMapTableReader EventMapTable;

	internal EventPtrTableReader EventPtrTable;

	internal EventTableReader EventTable;

	internal PropertyMapTableReader PropertyMapTable;

	internal PropertyPtrTableReader PropertyPtrTable;

	internal PropertyTableReader PropertyTable;

	internal MethodSemanticsTableReader MethodSemanticsTable;

	internal MethodImplTableReader MethodImplTable;

	internal ModuleRefTableReader ModuleRefTable;

	internal TypeSpecTableReader TypeSpecTable;

	internal ImplMapTableReader ImplMapTable;

	internal FieldRVATableReader FieldRvaTable;

	internal EnCLogTableReader EncLogTable;

	internal EnCMapTableReader EncMapTable;

	internal AssemblyTableReader AssemblyTable;

	internal AssemblyProcessorTableReader AssemblyProcessorTable;

	internal AssemblyOSTableReader AssemblyOSTable;

	internal AssemblyRefTableReader AssemblyRefTable;

	internal AssemblyRefProcessorTableReader AssemblyRefProcessorTable;

	internal AssemblyRefOSTableReader AssemblyRefOSTable;

	internal FileTableReader FileTable;

	internal ExportedTypeTableReader ExportedTypeTable;

	internal ManifestResourceTableReader ManifestResourceTable;

	internal NestedClassTableReader NestedClassTable;

	internal GenericParamTableReader GenericParamTable;

	internal MethodSpecTableReader MethodSpecTable;

	internal GenericParamConstraintTableReader GenericParamConstraintTable;

	internal DocumentTableReader DocumentTable;

	internal MethodDebugInformationTableReader MethodDebugInformationTable;

	internal LocalScopeTableReader LocalScopeTable;

	internal LocalVariableTableReader LocalVariableTable;

	internal LocalConstantTableReader LocalConstantTable;

	internal ImportScopeTableReader ImportScopeTable;

	internal StateMachineMethodTableReader StateMachineMethodTable;

	internal CustomDebugInformationTableReader CustomDebugInformationTable;

	internal static readonly byte[] WinRTPrefix;

	public MetadataReaderOptions Options => MetadataReaderOptions.None;

	public MetadataStringDecoder UTF8Decoder { get; }

	internal unsafe MetadataReader(byte* metadata, int length, MetadataReaderOptions options, MetadataStringDecoder? utf8Decoder, object? memoryOwner)
	{
	}

	private void ReadMetadataHeader(ref BlobReader memReader, out string versionString)
	{
		versionString = null;
	}

	private MetadataKind GetMetadataKind(string versionString)
	{
		return MetadataKind.Ecma335;
	}

	private StreamHeader[] ReadStreamHeaders(ref BlobReader memReader)
	{
		return null;
	}

	private void InitializeStreamReaders(in MemoryBlock metadataRoot, StreamHeader[] streamHeaders, out MetadataStreamKind metadataStreamKind, out MemoryBlock metadataTableStream, out MemoryBlock standalonePdbStream)
	{
		metadataStreamKind = default;
		metadataTableStream = default;
		standalonePdbStream = default;
	}

	private void ReadMetadataTableHeader(ref BlobReader reader, out HeapSizes heapSizes, out int[] metadataTableRowCounts, out TableMask sortedTables)
	{
		heapSizes = default;
		metadataTableRowCounts = null;
		sortedTables = default;
	}

	private static int[] ReadMetadataTableRowCounts(ref BlobReader memReader, ulong presentTableMask)
	{
		return null;
	}

	internal static void ReadStandalonePortablePdbStream(MemoryBlock pdbStreamBlock, int pdbStreamOffset, out DebugMetadataHeader debugMetadataHeader, out int[] externalTableRowCounts)
	{
		debugMetadataHeader = null;
		externalTableRowCounts = null;
	}

	private int GetReferenceSize(int[] rowCounts, TableIndex index)
	{
		return 0;
	}

	private void InitializeTableReaders(MemoryBlock metadataTablesMemoryBlock, HeapSizes heapSizes, int[] rowCounts, int[] externalRowCountsOpt)
	{
	}

	private static int[] CombineRowCounts(int[] local, int[] external, TableIndex firstLocalTableIndex)
	{
		return null;
	}

	private int ComputeCodedTokenSize(int largeRowSize, int[] rowCounts, TableMask tablesReferenced)
	{
		return 0;
	}

	private bool IsDeclaredSorted(TableMask index)
	{
		return false;
	}

	public string GetString(DocumentNameBlobHandle handle)
	{
		return null;
	}

	public Document GetDocument(DocumentHandle handle)
	{
		return default;
	}

	public MethodDebugInformation GetMethodDebugInformation(MethodDebugInformationHandle handle)
	{
		return default;
	}

	private int FindMscorlibAssemblyRefNoProjection()
	{
		return 0;
	}
}
