namespace BlackDeck;

[NullableContext(1)]
public interface IConfigCompensations
{

	public IReadOnlyList<IConfigCompensation> Compensations
	{
		 get { } //Length: 0
	}

	public IReadOnlyList<IConfigCompensation> get_Compensations() { }

}

