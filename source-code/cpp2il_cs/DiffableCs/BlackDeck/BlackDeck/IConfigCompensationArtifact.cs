namespace BlackDeck;

[NullableContext(1)]
public interface IConfigCompensationArtifact : IConfigCompensationBase
{

	public int CountForCompensation
	{
		 get { } //Length: 0
	}

	public bool IsEquipped
	{
		 get { } //Length: 0
	}

	public string SetId
	{
		 get { } //Length: 0
	}

	public int get_CountForCompensation() { }

	public bool get_IsEquipped() { }

	public string get_SetId() { }

}

