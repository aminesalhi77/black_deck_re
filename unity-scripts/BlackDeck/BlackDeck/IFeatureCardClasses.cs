using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureCardClasses : IFeature
{
	string GetLocalizedCardClass(ConfigEnums.CardClassType cardClass);

	bool IsCanBuyUpgrade(int level);

	UniTask RequestCardClassUpgrade(SourceData source, ConfigEnums.CardClassType cardClass, CancellationToken token);

	int GetAlertsCount();
}
