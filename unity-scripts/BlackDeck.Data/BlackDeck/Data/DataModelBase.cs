using System;
using JetBrains.Annotations;

namespace BlackDeck.Data;

[Serializable]
public abstract class DataModelBase
{
	[Pure]
	public virtual bool Validate()
	{
		return false;
	}
}
