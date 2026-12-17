using System;

namespace BlackDeck.UI;

public class CardAnimationSpeedController : IDisposable
{
	public delegate void SetAnimationSpeed(float animationSpeed);

	private IFeatureBattle _featureBattle;

	private SetAnimationSpeed _setAnimationSpeed;

	public void Init(SetAnimationSpeed setAnimationSpeed)
	{
	}

	public void Dispose()
	{
	}

	private void UpdateAnimationSpeed()
	{
	}

	private void SetAnimationSpeedInternal(float animationSpeed)
	{
	}
}
