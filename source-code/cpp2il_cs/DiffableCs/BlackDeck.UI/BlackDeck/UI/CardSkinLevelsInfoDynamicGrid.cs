namespace BlackDeck.UI;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
public sealed class CardSkinLevelsInfoDynamicGrid : DynamicGrid<CardSkinLevelInfoItem, CardSkinLevelInfoDynamicController>
{

	protected virtual string ElementPoolTag
	{
		 get { } //Length: 64
	}

	public CardSkinLevelsInfoDynamicGrid() { }

	protected virtual DynamicElement<CardSkinLevelInfoItem, CardSkinLevelInfoDynamicController> CreateDynamicElement() { }

	protected virtual string get_ElementPoolTag() { }

}

