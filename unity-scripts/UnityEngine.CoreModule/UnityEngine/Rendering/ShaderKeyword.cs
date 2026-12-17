using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering;

[NativeHeader("Runtime/Shaders/Keywords/KeywordSpaceScriptBindings.h")]
[NativeHeader("Runtime/Graphics/ShaderScriptBindings.h")]
[UsedByNativeCode]
public struct ShaderKeyword
{
	internal string m_Name = null;

	internal uint m_Index = 0u;

	internal bool m_IsLocal = false;

	internal bool m_IsCompute = false;

	internal bool m_IsValid = false;

	public string name => null;

	[FreeFunction("ShaderScripting::GetGlobalKeywordCount")]
	internal static uint GetGlobalKeywordCount()
	{
		return 0u;
	}

	[FreeFunction("ShaderScripting::GetGlobalKeywordIndex")]
	internal static uint GetGlobalKeywordIndex(string keyword)
	{
		return 0u;
	}

	[FreeFunction("ShaderScripting::CreateGlobalKeyword")]
	internal static void CreateGlobalKeyword(string keyword)
	{
	}

	public ShaderKeyword(string keywordName)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
