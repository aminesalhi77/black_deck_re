using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck;

public interface IConfigSound
{
	float SpamDelay { get; }

	IReadOnlyList<AudioClip> ClipsList { get; }
}
