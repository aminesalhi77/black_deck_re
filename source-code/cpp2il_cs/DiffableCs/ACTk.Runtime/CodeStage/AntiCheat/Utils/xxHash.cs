namespace CodeStage.AntiCheat.Utils;

public class xxHash
{
	private const uint PRIME32_1 = 2654435761; //Field offset: 0x0
	private const uint PRIME32_2 = 2246822519; //Field offset: 0x0
	private const uint PRIME32_3 = 3266489917; //Field offset: 0x0
	private const uint PRIME32_4 = 668265263; //Field offset: 0x0
	private const uint PRIME32_5 = 374761393; //Field offset: 0x0

	public xxHash() { }

	[NullableContext(1)]
	public static uint CalculateHash(Byte[] buf, int len, uint seed) { }

}

