namespace BlackDeck.Data;

[Nullable(0)]
[NullableContext(1)]
public struct FileInfo
{
	public string Group; //Field offset: 0x0
	public string Path; //Field offset: 0x8
	public Version Version; //Field offset: 0x10
	public long Session; //Field offset: 0x18

	public virtual string ToString() { }

}

