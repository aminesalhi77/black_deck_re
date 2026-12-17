using System;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IFeatureApplication : IFeature
{
	ConfigEnums.GameMode GameMode { get; set; }

	bool IsFatalError { get; }

	bool IsReady { get; }

	bool OpenDefeatHelpDialog { get; set; }

	bool IsBetaAvailable { get; }

	bool IsPurchasesAvailable { get; }

	string BuildHash { get; }

	event Action OnReady;

	event Action OnFocus;

	event Action OnIsBetaAvailableChanged;

	void Reconnect();

	UniTask TryShowRateUs();

	void OpenLink(string link);

	string GetBuildInfoString();

	bool IsValidBundles();

	void LoadingCompleted();

	void SaveStatistics();

	void ChangeServer();

	void SetIsBetaAvailable(bool isBetaAvailable);
}
