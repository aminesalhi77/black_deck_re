using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace BlackDeck;

public interface IXPBoostFeature : IFeature
{
	bool IsActive { get; }

	bool IsBoostEndSoon { get; }

	bool IsNeedResetShowTimer { get; }

	event Action<bool> OnStateChanged;

	UniTask UseBoost(int amount, CancellationToken token);

	string GetTimeLeft();

	void CheckToActivate();

	bool IsNeedShowPopUp(DataTypes.OfferDisplayArea displayArea);

	void ResetShowPopUpCooldown(bool isNeedReset = true);
}
