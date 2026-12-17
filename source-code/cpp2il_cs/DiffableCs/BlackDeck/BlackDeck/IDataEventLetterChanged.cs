namespace BlackDeck;

[NullableContext(1)]
public interface IDataEventLetterChanged : IDataEventBase, IEventBase
{

	public IDataModelLetter Letter
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public IDataModelLetter get_Letter() { }

	public void set_Letter(IDataModelLetter value) { }

}

