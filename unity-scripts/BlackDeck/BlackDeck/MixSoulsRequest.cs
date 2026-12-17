namespace BlackDeck;

public sealed class MixSoulsRequest : BaseRequest<MixSoulsRequest, MixSoulsResult>
{
	public ConfigEnums.ResourceType TargetSoul;

	public ConfigEnums.ResourceType SacrificeSoul;

	public ConfigEnums.ResourceType PriceRes;

	public int Amount;

	public int SacrificeCount;
}
