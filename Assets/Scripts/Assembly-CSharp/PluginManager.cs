using System;
using System.IO;
using System.Reflection;
using Timber_and_Stone.API;
using Timber_and_Stone.API.Event;

internal class PluginManager : AManager<PluginManager>, IEventListener
{
	private Assembly assembly;

	private IPlugin plugin;

	private void Start()
	{
		if (!File.Exists("./saves/plugin.dll"))
		{
			return;
		}
		IPlugin plugin = LoadPlugin("./saves/plugin.dll");
		if (plugin == null)
		{
			return;
		}
		this.plugin = plugin;
		try
		{
			this.plugin.OnLoad();
			this.plugin.OnEnable();
		}
		catch (Exception ex)
		{
			AManager<GUIManager>.getInstance().AddTextLine(ex.Message);
			string[] array = ex.StackTrace.Split('\n');
			foreach (string newLine in array)
			{
				AManager<GUIManager>.getInstance().AddTextLine(newLine);
			}
		}
	}

	private IPlugin LoadPlugin(string file)
	{
		if (File.Exists(file))
		{
			try
			{
				assembly = Assembly.Load(File.ReadAllBytes(file));
				Type[] types = assembly.GetTypes();
				foreach (Type type in types)
				{
					if (typeof(IPlugin).IsAssignableFrom(type) && type.IsClass)
					{
						return (IPlugin)Activator.CreateInstance(type);
					}
				}
			}
			catch (Exception ex)
			{
				AManager<GUIManager>.getInstance().AddTextLine("Could not load mod: '" + file + "'");
				AManager<GUIManager>.getInstance().AddTextLine("  " + ex.Message);
			}
		}
		return null;
	}
}
