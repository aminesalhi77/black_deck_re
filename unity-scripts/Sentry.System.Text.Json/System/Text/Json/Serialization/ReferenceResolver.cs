namespace System.Text.Json.Serialization;

internal abstract class ReferenceResolver
{
	public abstract string GetReference(object value, out bool alreadyExists);

	internal virtual void PopReferenceForCycleDetection()
	{
	}

	internal virtual void PushReferenceForCycleDetection(object value)
	{
	}

	internal virtual bool ContainsReferenceForCycleDetection(object value)
	{
		return false;
	}
}
