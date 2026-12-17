namespace BlackDeck;

[NullableContext(1)]
public interface IFeatureAutoEquipDeck : IFeature
{

	public event Action<String> OnAutoEquipDeck
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_OnAutoEquipDeck(Action<String> value) { }

	public UniTask AutoEquipDeck(string deckId, IReadOnlyList<String> availableTags, CancellationToken token) { }

	public AutoEquipState GetAutoEquipState(string deckId, IReadOnlyList<String> availableTags) { }

	[CompilerGenerated]
	public void remove_OnAutoEquipDeck(Action<String> value) { }

	public void ResetAllDecks() { }

	public void ResetDeck(string deckId) { }

	public UniTask UndoAutoEquipDeck(string deckId, CancellationToken token) { }

}

