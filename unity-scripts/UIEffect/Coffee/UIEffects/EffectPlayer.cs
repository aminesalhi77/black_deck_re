using System;
using System.Collections.Generic;
using UnityEngine;

namespace Coffee.UIEffects;

[Serializable]
public class EffectPlayer
{
	[Tooltip("Playing.")]
	[Header("Effect Player")]
	public bool play;

	[Range(0f, 10f)]
	[Tooltip("Initial play delay.")]
	public float initialPlayDelay;

	[Range(0.01f, 10f)]
	[Tooltip("Duration.")]
	public float duration;

	[Tooltip("Loop.")]
	public bool loop;

	[Tooltip("Delay before looping.")]
	[Range(0f, 10f)]
	public float loopDelay;

	[Tooltip("Update mode")]
	public AnimatorUpdateMode updateMode;

	private static List<Action> s_UpdateActions;

	private float _time;

	private Action<float> _callback;

	public void OnEnable(Action<float> callback = null)
	{
	}

	public void OnDisable()
	{
	}

	public void Play(bool reset, Action<float> callback = null)
	{
	}

	public void Stop(bool reset)
	{
	}

	private void OnWillRenderCanvases()
	{
	}
}
