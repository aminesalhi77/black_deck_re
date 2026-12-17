using System.Collections.Generic;

namespace System.Text.Json.Serialization;

internal sealed class PreserveReferenceResolver : ReferenceResolver
{
	private uint _referenceCount;

	private readonly Dictionary<string, object> _referenceIdToObjectMap;

	private readonly Dictionary<object, string> _objectToReferenceIdMap;

	public PreserveReferenceResolver(bool writing)
	{
	}

	public override string GetReference(object value, out bool alreadyExists)
	{
		alreadyExists = default;
		return null;
	}
}
