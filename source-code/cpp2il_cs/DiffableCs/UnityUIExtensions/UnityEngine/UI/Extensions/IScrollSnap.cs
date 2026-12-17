namespace UnityEngine.UI.Extensions;

internal interface IScrollSnap
{

	public void ChangePage(int page) { }

	public int CurrentPage() { }

	public void SetLerp(bool value) { }

	public void StartScreenChange() { }

}

