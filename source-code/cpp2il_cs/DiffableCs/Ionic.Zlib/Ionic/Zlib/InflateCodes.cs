namespace Ionic.Zlib;

[Nullable(0)]
[NullableContext(1)]
internal sealed class InflateCodes
{
	internal int mode; //Field offset: 0x10
	internal int len; //Field offset: 0x14
	internal Int32[] tree; //Field offset: 0x18
	internal int tree_index; //Field offset: 0x20
	internal int need; //Field offset: 0x24
	internal int lit; //Field offset: 0x28
	internal int bitsToGet; //Field offset: 0x2C
	internal int dist; //Field offset: 0x30
	internal byte lbits; //Field offset: 0x34
	internal byte dbits; //Field offset: 0x35
	internal Int32[] ltree; //Field offset: 0x38
	internal int ltree_index; //Field offset: 0x40
	internal Int32[] dtree; //Field offset: 0x48
	internal int dtree_index; //Field offset: 0x50

	internal InflateCodes() { }

	internal int InflateFast(int bl, int bd, Int32[] tl, int tl_index, Int32[] td, int td_index, InflateBlocks s, ZlibCodec z) { }

	internal void Init(int bl, int bd, Int32[] tl, int tl_index, Int32[] td, int td_index) { }

	internal int Process(InflateBlocks blocks, int r) { }

}

