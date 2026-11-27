using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(NetworkMenuClick))]
public class NetworkMenuCLI : MonoBehaviour
{
	private NetworkMenuClick click;

	void Start()
	{
		click = GetComponentInParent<NetworkMenuClick>();

		var args = GetCommandlineArgs();

		if (args.TryGetValue("-net", out string mode))
		{
			switch (mode)
			{
				case "server":
					throw new Exception("no server mode aviable");
				case "host":
					click.PlayHost();
					break;
				case "client":
					click.PlayClient();
					break;
			}
		}
	}

	private Dictionary<string, string> GetCommandlineArgs()
	{
		Dictionary<string, string> argDictionary = new Dictionary<string, string>();

		var args = System.Environment.GetCommandLineArgs();

		for (int i = 0; i < args.Length; ++i)
		{
			var arg = args[i].ToLower();
			if (arg.StartsWith("-"))
			{
				var value = i < args.Length - 1 ? args[i + 1].ToLower() : null;
				value = (value?.StartsWith("-") ?? false) ? null : value;

				argDictionary.Add(arg, value);
			}
		}
		return argDictionary;
	}
}
