using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureOnApplicationResume
{
	UniTask OnApplicationResume();
}
