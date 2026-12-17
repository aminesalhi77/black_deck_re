using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace BlackDeck;

public abstract class ObscuredConverterBase : JsonConverter
{
	private static HashSet<Type> _canConvert;

	public override bool CanConvert(Type objectType)
	{
		return false;
	}
}
