namespace BlackDeck;

public interface IDataModelNotifications
{
	bool IsDisable { get; }

	bool DisabledSent { get; }

	int Timezone { get; }

	string Language { get; }

	string PushToken { get; }
}
