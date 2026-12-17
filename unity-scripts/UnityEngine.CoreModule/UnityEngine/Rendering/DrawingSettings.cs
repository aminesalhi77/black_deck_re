using System;

namespace UnityEngine.Rendering;

public struct DrawingSettings(ShaderTagId shaderPassName, SortingSettings sortingSettings) : IEquatable<DrawingSettings>
{
	public static readonly int maxShaderPasses;

	private SortingSettings m_SortingSettings = default;

	internal unsafe fixed int shaderPassNames[16];

	private PerObjectData m_PerObjectData = PerObjectData.None;

	private DrawRendererFlags m_Flags = DrawRendererFlags.None;

	private int m_OverrideShaderID = 0;

	private int m_OverrideShaderPassIndex = 0;

	private int m_OverrideMaterialInstanceId = 0;

	private int m_OverrideMaterialPassIndex = 0;

	private int m_fallbackMaterialInstanceId = 0;

	private int m_MainLightIndex = 0;

	private int m_UseSrpBatcher = 0;

	public PerObjectData perObjectData
	{
		set
		{
		}
	}

	public Material overrideMaterial
	{
		set
		{
		}
	}

	public Shader overrideShader
	{
		set
		{
		}
	}

	public int overrideMaterialPassIndex
	{
		set
		{
		}
	}

	public int overrideShaderPassIndex
	{
		set
		{
		}
	}

	public ShaderTagId GetShaderPassName(int index)
	{
		return default;
	}

	public void SetShaderPassName(int index, ShaderTagId shaderPassName)
	{
	}

	public bool Equals(DrawingSettings other)
	{
		return false;
	}

	public override bool Equals(object obj)
	{
		return false;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public static bool operator ==(DrawingSettings left, DrawingSettings right)
	{
		return false;
	}
}
