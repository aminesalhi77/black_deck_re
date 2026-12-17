namespace System.Text.Json.Serialization;

internal abstract class ReferenceHandler
{
	internal ReferenceHandlingStrategy HandlingStrategy;

	private static readonly ReferenceHandler IgnoreCycles;

	public static ReferenceHandler Preserve { get; }

	public abstract ReferenceResolver CreateResolver();

	internal virtual ReferenceResolver CreateResolver(bool writing)
	{
		return null;
	}
}
