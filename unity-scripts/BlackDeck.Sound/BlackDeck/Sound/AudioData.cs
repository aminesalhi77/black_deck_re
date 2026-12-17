using System;

namespace BlackDeck.Sound;

[Serializable]
public class AudioData : IAudioData
{
	public string AudioName { get; }

	public float Timer { get; }

	public AudioData(string audioName, float timer)
	{
	}
}
