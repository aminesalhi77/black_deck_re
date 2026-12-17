using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureCardConverter : IFeature
{
	event Action<IDataEventCardConvert> OnCardConvert;

	IExpCard GetConverterResourceCard(int amount);

	List<ICardBase> GetAllSacrificeCards();

	ConfigEnums.ResourceType GetConverterResourceType();

	int GetConvertPrice(IReadOnlyList<ICardBase> sacrificeCards);

	int GetConvertAmount(IReadOnlyList<ICardBase> sacrificeCards);

	int GetConvertAmount(ICardBase card);

	bool CheckConvertPrice(IReadOnlyList<ICardBase> sacrificeCards);

	UniTask Convert(IReadOnlyList<ICardBase> sacrifices);

	int GetFoodConverterAlert();

	IReadOnlyList<IConfigConverterItem> GetFoodConverterItems();
}
