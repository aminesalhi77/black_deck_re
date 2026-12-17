namespace BlackDeck;

public static class MonoBehaviourValidator
{

	[NullableContext(1)]
	public static void Validate(T component) { }

}

