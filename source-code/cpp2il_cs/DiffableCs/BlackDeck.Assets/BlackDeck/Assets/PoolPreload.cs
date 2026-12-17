namespace BlackDeck.Assets;

[Nullable(0)]
[NullableContext(1)]
public sealed class PoolPreload
{
	[SerializeField]
	public string poolTag; //Field offset: 0x10
	[SerializeField]
	public MonoBehaviour monoBehaviour; //Field offset: 0x18

	public PoolPreload() { }

}

