namespace UnityEngine.UI.Extensions;

[Nullable(0)]
[NullableContext(1)]
public static class ShaderLibrary
{
	public static Dictionary<String, Shader> shaderInstances; //Field offset: 0x0
	public static Shader[] preLoadedShaders; //Field offset: 0x8

	private static ShaderLibrary() { }

	public static Shader GetShaderInstance(string shaderName) { }

}

