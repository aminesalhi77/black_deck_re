namespace UnityEngine.UI.Extensions.Tweens;

internal interface ITweenValue
{

	public float duration
	{
		 get { } //Length: 0
	}

	public bool ignoreTimeScale
	{
		 get { } //Length: 0
	}

	public void Finished() { }

	public float get_duration() { }

	public bool get_ignoreTimeScale() { }

	public void TweenValue(float floatPercentage) { }

	public bool ValidTarget() { }

}

