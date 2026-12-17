using System;
using System.Collections.Generic;
using Sentry.Unity.Integrations;
using UnityEngine;

namespace Sentry.Unity;

public sealed class SentryUnityOptions : SentryOptions
{
	public const string PackageName = "io.sentry.unity";

	private CompressionLevelWithAuto _requestBodyCompressionLevel;

	private Func<bool>? _beforeCaptureScreenshot;

	private Func<bool>? _beforeCaptureViewHierarchy;

	internal string? _defaultUserId;

	internal bool MultiThreading;

	public bool Enabled { get; set; }

	public bool AutoStartupTraces { get; set; }

	public bool AutoSceneLoadTraces { get; set; }

	public bool CaptureInEditor { get; set; }

	public bool EnableLogDebouncing { get; set; }

	public TimeSpan DebounceTimeLog { get; set; }

	public TimeSpan DebounceTimeWarning { get; set; }

	public TimeSpan DebounceTimeError { get; set; }

	public new CompressionLevelWithAuto RequestBodyCompressionLevel
	{
		get
		{
			return CompressionLevelWithAuto.Optimal;
		}
		set
		{
		}
	}

	public bool AttachScreenshot { get; set; }

	public bool AttachViewHierarchy { get; set; }

	public int MaxViewHierarchyRootObjects { get; set; }

	public int MaxViewHierarchyObjectChildCount { get; set; }

	public int MaxViewHierarchyDepth { get; set; }

	public ScreenshotQuality ScreenshotQuality { get; set; }

	public int ScreenshotCompression { get; set; }

	public bool CaptureLogErrorEvents { get; set; }

	public Dictionary<LogType, bool> AddBreadcrumbsForLogType { get; set; }

	public TimeSpan AnrTimeout { get; set; }

	public bool FilterBadGatewayExceptions { get; set; }

	public bool IosNativeSupportEnabled { get; set; }

	public NativeInitializationType IosNativeInitializationType { get; set; }

	public bool AndroidNativeSupportEnabled { get; set; }

	public NativeInitializationType AndroidNativeInitializationType { get; set; }

	public bool NdkIntegrationEnabled { get; set; }

	public bool NdkScopeSyncEnabled { get; set; }

	public bool WindowsNativeSupportEnabled { get; set; }

	public bool MacosNativeSupportEnabled { get; set; }

	public bool LinuxNativeSupportEnabled { get; set; }

	public bool Il2CppLineNumberSupportEnabled { get; set; }

	public bool PerformanceAutoInstrumentationEnabled { get; set; }

	public new StackTraceMode StackTraceMode { get; private set; }

	internal Func<bool>? BeforeCaptureScreenshotInternal => null;

	internal Func<bool>? BeforeCaptureViewHierarchyInternal => null;

	internal string? DefaultUserId
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal ContextWriter? NativeContextWriter { get; set; }

	internal Action? NativeSupportCloseCallback { get; set; }

	internal List<string> SdkIntegrationNames { get; set; }

	public void SetBeforeCaptureScreenshot(Func<bool> beforeAttachScreenshot)
	{
	}

	public void SetBeforeCaptureViewHierarchy(Func<bool> beforeAttachViewHierarchy)
	{
	}

	public SentryUnityOptions()
	{
	}

	internal SentryUnityOptions(bool isBuilding, IApplication application)
	{
	}

	internal SentryUnityOptions(SentryMonoBehaviour behaviour, IApplication application, bool isBuilding)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
