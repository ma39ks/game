using System.Collections.Generic;
using UnityEngine;

namespace Timber_and_Stone
{

internal class VSDebug : MonoBehaviour
{
	private class SLine
	{
		public Vector3 p1;

		public Vector3 p2;

		public float time;

		public SLine(Vector3i p1, Vector3i p2, float time)
		{
			this.p1 = Coordinate.FromBlock(p1).world + Vector3.up / 100f;
			this.p2 = Coordinate.FromBlock(p2).world + Vector3.up / 100f;
			this.time = unityTime + time;
		}
	}

	public static readonly bool vsdebug = false;

	private static object sync = new object();

	private static Queue<SLine> lines = new Queue<SLine>();

	private static Queue<string> messages = new Queue<string>();

	private static float unityTime;

	private Material mat;

	public static void Line(Vector3i p1, Vector3i p2)
	{
		if (!vsdebug)
		{
			return;
		}
		lock (sync)
		{
			lines.Enqueue(new SLine(p1, p2, 1f));
		}
	}

	public static void Debug(string message)
	{
		if (!vsdebug)
		{
			return;
		}
		lock (sync)
		{
			messages.Enqueue(message);
		}
	}

	private void Awake()
	{
		if (vsdebug)
		{
			Application.RegisterLogCallback(HandleLog);
		}
		// shortcut: original inline "Lines/Colored Blended" shader source no longer compiles on Unity 6; fall back to a built-in colored shader (vsdebug=false by default, so this path stays dormant)
		Shader vsShader = Shader.Find("Hidden/Internal-Colored") ?? Shader.Find("UI/Default");
		mat = vsShader != null ? new Material(vsShader) : null;
	}

	private void Update()
	{
		unityTime = Time.time;
		lock (sync)
		{
			for (int num = messages.Count; num > 0; num--)
			{
				AManager<GUIManager>.getInstance().AddTextLine(messages.Dequeue());
			}
		}
	}

	private void OnPostRender()
	{
		if (mat == null)
		{
			return;
		}
		Color c = new Color(0.1f, 0.1f, 0.1f, 0.9f);
		Color c2 = new Color(0.9f, 0.9f, 0.9f, 0.9f);
		lock (sync)
		{
			while (lines.Count > 0 && lines.Peek().time < Time.time)
			{
				lines.Dequeue();
			}
			GL.PushMatrix();
			GL.LoadIdentity();
			GL.LoadProjectionMatrix(Camera.main.projectionMatrix);
			GL.MultMatrix(Camera.main.worldToCameraMatrix);
			mat.SetPass(0);
			GL.Begin(1);
			foreach (SLine line in lines)
			{
				GL.Color(c);
				GL.Vertex(line.p1);
				GL.Color(c2);
				GL.Vertex(line.p2);
			}
			GL.End();
			GL.PopMatrix();
		}
	}

	private void HandleLog(string logString, string stackTrace, LogType type)
	{
		if (type != LogType.Log)
		{
			AManager<GUIManager>.getInstance().AddTextLine(type.ToString() + ": " + logString);
			string[] array = stackTrace.Split('\n');
			foreach (string text in array)
			{
				AManager<GUIManager>.getInstance().AddTextLine("  " + text);
			}
		}
	}
}
}
