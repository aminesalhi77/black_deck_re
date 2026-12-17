namespace Google.Protobuf;

public static class ExtensionSet
{

	public static void Clear(ref ExtensionSet<TTarget>& set, Extension<TTarget, TValue> extension) { }

	public static void Clear(ref ExtensionSet<TTarget>& set, RepeatedExtension<TTarget, TValue> extension) { }

	public static ExtensionSet<TTarget> Clone(ExtensionSet<TTarget> set) { }

	public static TValue Get(ref ExtensionSet<TTarget>& set, Extension<TTarget, TValue> extension) { }

	public static RepeatedField<TValue> Get(ref ExtensionSet<TTarget>& set, RepeatedExtension<TTarget, TValue> extension) { }

	public static RepeatedField<TValue> GetOrInitialize(ref ExtensionSet<TTarget>& set, RepeatedExtension<TTarget, TValue> extension) { }

	public static bool Has(ref ExtensionSet<TTarget>& set, Extension<TTarget, TValue> extension) { }

	public static void MergeFrom(ref ExtensionSet<TTarget>& first, ExtensionSet<TTarget> second) { }

	public static void Set(ref ExtensionSet<TTarget>& set, Extension<TTarget, TValue> extension, TValue value) { }

	private static bool TryGetValue(ref ExtensionSet<TTarget>& set, Extension extension, out IExtensionValue value) { }

	public static bool TryMergeFieldFrom(ref ExtensionSet<TTarget>& set, ref ParseContext ctx) { }

}

