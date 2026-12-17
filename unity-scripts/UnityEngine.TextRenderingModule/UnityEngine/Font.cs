using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine;

[StaticAccessor("TextRenderingPrivate", StaticAccessorType.DoubleColon)]
[NativeHeader("Modules/TextRendering/Public/Font.h")]
[NativeClass("TextRendering::Font")]
[NativeHeader("Modules/TextRendering/Public/FontImpl.h")]
public sealed class Font : Object
{
	public delegate void FontTextureRebuildCallback();

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action<Font> m_textureRebuilt;

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private FontTextureRebuildCallback m_m_FontTextureRebuildCallback;

	public Material material
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public string[] fontNames
	{
		get
		{
			return null;
		}
		[param: Unmarshalled]
		set
		{
		}
	}

	public bool dynamic => false;

	public int ascent => 0;

	public int fontSize => 0;

	public CharacterInfo[] characterInfo
	{
		[FreeFunction("TextRenderingPrivate::GetFontCharacterInfo", HasExplicitThis = true)]
		get
		{
			return null;
		}
		[FreeFunction("TextRenderingPrivate::SetFontCharacterInfo", HasExplicitThis = true)]
		[param: Unmarshalled]
		set
		{
		}
	}

	[NativeProperty("LineSpacing", false, TargetType.Function)]
	public int lineHeight => 0;

	[Obsolete("Font.textureRebuildCallback has been deprecated. Use Font.textureRebuilt instead.")]
	public FontTextureRebuildCallback textureRebuildCallback
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public static event Action<Font> textureRebuilt
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	private event FontTextureRebuildCallback m_FontTextureRebuildCallback
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public Font()
	{
	}

	public Font(string name)
	{
	}

	private Font(string[] names, int size)
	{
	}

	public static Font CreateDynamicFontFromOSFont(string fontname, int size)
	{
		return null;
	}

	public static Font CreateDynamicFontFromOSFont(string[] fontnames, int size)
	{
		return null;
	}

	[RequiredByNativeCode]
	internal static void InvokeTextureRebuilt_Internal(Font font)
	{
	}

	public static int GetMaxVertsForString(string str)
	{
		return 0;
	}

	internal static Font GetDefault()
	{
		return null;
	}

	public bool HasCharacter(char c)
	{
		return false;
	}

	private bool HasCharacter(int c)
	{
		return false;
	}

	public static string[] GetOSInstalledFontNames()
	{
		return null;
	}

	public static string[] GetPathsToOSFonts()
	{
		return null;
	}

	private static void Internal_CreateFont([Writable] Font self, string name)
	{
	}

	private static void Internal_CreateFontFromPath([Writable] Font self, string fontPath)
	{
	}

	private static void Internal_CreateDynamicFont([Writable] Font self, [Unmarshalled] string[] _names, int size)
	{
	}

	[FreeFunction("TextRenderingPrivate::GetCharacterInfo", HasExplicitThis = true)]
	public bool GetCharacterInfo(char ch, out CharacterInfo info, [DefaultValue("0")] int size, [DefaultValue("FontStyle.Normal")] FontStyle style)
	{
		info = default;
		return false;
	}

	[ExcludeFromDocs]
	public bool GetCharacterInfo(char ch, out CharacterInfo info, int size)
	{
		info = default;
		return false;
	}

	[ExcludeFromDocs]
	public bool GetCharacterInfo(char ch, out CharacterInfo info)
	{
		info = default;
		return false;
	}

	public void RequestCharactersInTexture(string characters, [DefaultValue("0")] int size, [DefaultValue("FontStyle.Normal")] FontStyle style)
	{
	}

	[ExcludeFromDocs]
	public void RequestCharactersInTexture(string characters, int size)
	{
	}

	[ExcludeFromDocs]
	public void RequestCharactersInTexture(string characters)
	{
	}
}
