using System;

namespace BlackDeck;

[Serializable]
public enum BackendType
{
	Unknown = -1,
	Develop = 0,
	Stage = 1,
	Production = 2
}
