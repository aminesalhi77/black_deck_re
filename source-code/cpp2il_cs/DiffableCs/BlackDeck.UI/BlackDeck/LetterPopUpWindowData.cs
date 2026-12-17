namespace BlackDeck;

[Nullable(0)]
[NullableContext(1)]
public class LetterPopUpWindowData : WindowData
{
	public IDataModelLetter Letter; //Field offset: 0x10

	public LetterPopUpWindowData(IDataModelLetter letter) { }

}

