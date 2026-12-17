namespace BlackDeck;

public interface IConfigCompensationArtifact : IConfigCompensationBase
{
	string SetId { get; }

	int CountForCompensation { get; }

	bool IsEquipped { get; }
}
