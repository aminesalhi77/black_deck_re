namespace BlackDeck;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
public sealed class MixSoulsRequest : BaseRequest<MixSoulsRequest, MixSoulsResult>
{
	public ResourceType TargetSoul; //Field offset: 0x48
	public ResourceType SacrificeSoul; //Field offset: 0x4C
	public ResourceType PriceRes; //Field offset: 0x50
	public int Amount; //Field offset: 0x54
	public int SacrificeCount; //Field offset: 0x58

	public MixSoulsRequest() { }

}

