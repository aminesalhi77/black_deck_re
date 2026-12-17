namespace BlackDeck;

[NullableContext(1)]
public interface IDataModelNotifications
{

	public bool DisabledSent
	{
		 get { } //Length: 0
	}

	public bool IsDisable
	{
		 get { } //Length: 0
	}

	public string Language
	{
		 get { } //Length: 0
	}

	public string PushToken
	{
		 get { } //Length: 0
	}

	public int Timezone
	{
		 get { } //Length: 0
	}

	public bool get_DisabledSent() { }

	public bool get_IsDisable() { }

	public string get_Language() { }

	public string get_PushToken() { }

	public int get_Timezone() { }

}

