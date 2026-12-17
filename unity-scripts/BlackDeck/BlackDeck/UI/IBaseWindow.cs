using System;
using UnityEngine;

namespace BlackDeck.UI;

public interface IBaseWindow : IPoolElement, ICleanNameProvider
{
	ConfigEnums.WindowType WindowType { get; }

	TimeSpan WindowLiveTime { get; }

	bool Visible { get; }

	void Show(bool animated = true, bool noUseTimeScale = false);

	void AddData(WindowData data);

	void Hide(bool animated = true);

	void FastHide();

	void OnBack();

	void OnVisible();

	void SetOrderCanvases(int order);

	void EnableCanvases();

	void DisableCanvases();

	void SetParent(Transform parent, bool worldPositionStays = false);

	void SetAsLastSibling();
}
