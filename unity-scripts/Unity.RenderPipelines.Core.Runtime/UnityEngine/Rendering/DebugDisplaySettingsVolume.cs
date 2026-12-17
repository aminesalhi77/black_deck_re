using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering;

public class DebugDisplaySettingsVolume : IDebugDisplaySettingsData, IDebugDisplaySettingsQuery
{
	private static class Styles
	{
		public static readonly GUIContent none;

		public static readonly GUIContent editorCamera;
	}

	private static class Strings
	{
		public static readonly string none;

		public static readonly string camera;

		public static readonly string parameter;

		public static readonly string component;

		public static readonly string debugViewNotSupported;

		public static readonly string parameterNotOverrided;

		public static readonly string volumeInfo;

		public static readonly string gameObject;

		public static readonly string resultValue;

		public static readonly string resultValueTooltip;

		public static readonly string globalDefaultValue;

		public static readonly string globalDefaultValueTooltip;

		public static readonly string qualityLevelValue;

		public static readonly string qualityLevelValueTooltip;

		public static readonly string global;

		public static readonly string local;

		public static readonly string volumeProfile;
	}

	internal static class WidgetFactory
	{
		private struct VolumeParameterChain
		{
			public DebugUI.Widget.NameAndTooltip nameAndTooltip;

			public VolumeProfile volumeProfile;

			public VolumeComponent volumeComponent;

			public Volume volume;
		}

		private static DebugUI.Value s_EmptyDebugUIValue;

		public static DebugUI.EnumField CreateComponentSelector(SettingsPanel panel, Action<DebugUI.Field<int>, int> refresh)
		{
			return null;
		}

		public static DebugUI.ObjectPopupField CreateCameraSelector(SettingsPanel panel, Action<DebugUI.Field<Object>, Object> refresh)
		{
			return null;
		}

		private static DebugUI.Widget CreateVolumeParameterWidget(string name, bool isResultParameter, VolumeParameter param, Func<bool> isHiddenCallback = null)
		{
			return null;
		}

		private static VolumeComponent GetSelectedVolumeComponent(VolumeProfile profile, Type selectedType)
		{
			return null;
		}

		private static List<VolumeParameterChain> GetResolutionChain(DebugDisplaySettingsVolume data)
		{
			return null;
		}

		public static DebugUI.Table CreateVolumeTable(DebugDisplaySettingsVolume data)
		{
			return null;
		}

		private static void SetTableColumnVisibility(DebugDisplaySettingsVolume data, DebugUI.Table table)
		{
		}

		private static void GenerateTableColumns(DebugUI.Table table, DebugDisplaySettingsVolume data, List<VolumeParameterChain> resolutionChain)
		{
		}

		private static void GenerateTableRows(DebugUI.Table table, List<VolumeParameterChain> resolutionChain)
		{
		}
	}

	[DisplayInfo(name = "Volume", order = int.MaxValue)]
	internal class SettingsPanel : DebugDisplaySettingsPanel<DebugDisplaySettingsVolume>
	{
		private DebugUI.Table m_VolumeTable;

		public SettingsPanel(DebugDisplaySettingsVolume data)
			: base((DebugDisplaySettingsVolume)null)
		{
		}

		private void Refresh()
		{
		}
	}

	internal int volumeComponentEnumIndex;

	public IVolumeDebugSettings2 volumeDebugSettings { get; }

	public bool AreAnySettingsActive => false;

	public bool IsPostProcessingAllowed => false;

	public bool IsLightingActive => false;

	public DebugDisplaySettingsVolume(IVolumeDebugSettings2 volumeDebugSettings)
	{
	}

	public bool TryGetScreenClearColor(ref Color color)
	{
		return false;
	}

	public IDebugDisplaySettingsPanelDisposable CreatePanel()
	{
		return null;
	}
}
