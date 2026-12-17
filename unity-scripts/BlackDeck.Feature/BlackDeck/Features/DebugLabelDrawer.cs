using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackDeck.Features;

public class DebugLabelDrawer : MonoBehaviour
{
	private abstract class Drawer
	{
		public abstract void Draw(Action<IPoolElement, string> drawAction);
	}

	private class Drawer<T> : Drawer where T : notnull, IPoolElement
	{
		private IAssets _assets;

		private Func<T, string> _labelFunction;

		public Drawer(IAssets assets, Func<T, string> labelFunction)
		{
		}

		public override void Draw(Action<IPoolElement, string> drawAction)
		{
		}
	}

	private Texture2D _backgroundTexture;

	private Texture2D _transparentTexture;

	private readonly Dictionary<Type, Drawer> _drawers;

	private void Awake()
	{
	}

	public void AddTypeForDrawer<T>(Func<T, string> labelFunction) where T : notnull, IPoolElement
	{
	}

	public void RemoveTypeForDrawer<T>() where T : IPoolElement
	{
	}

	private void OnGUI()
	{
	}

	private void DrawLabel(IPoolElement poolElement, string label)
	{
	}
}
