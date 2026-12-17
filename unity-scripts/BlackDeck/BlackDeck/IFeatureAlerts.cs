using System;

namespace BlackDeck;

public interface IFeatureAlerts : IFeature
{
	event Action OnChanged;

	int GetAlertCount(AlertType alertType);

	int GetAlertCount(string alertName);

	void UpdateAlert();

	void OpenFeature(ConfigEnums.LockFeature lockFeature);

	void OnSummonPanelTap(AlertType alertType);
}
