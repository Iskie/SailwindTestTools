using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace SailwindTestTools
{
	[BepInPlugin(PLUGIN_GUID, PLUGIN_NAME, PLUGIN_VERSION)]
	[BepInProcess("Sailwind.exe")]
	internal class Plugin : BaseUnityPlugin
	{
		private const string PLUGIN_GUID = "com.Iskie.SailwindTestTools";
		private const string PLUGIN_NAME = "Test Tools";
		private const string PLUGIN_VERSION = "1.0.0";

		internal new static ManualLogSource Logger;

		internal static ConfigEntry<bool> forceDamageLevel;
		internal static ConfigEntry<float> forcedDamagePercent;

		internal static ConfigEntry<bool> forceWaterLevel;
		internal static ConfigEntry<float> forcedWaterPercent;
		private void Awake()
		{
			Logger = base.Logger;

			Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), PLUGIN_GUID);

			forceDamageLevel = Config.Bind(
				"Damage Control",
				"Force Ship Damage",
				false,
				"Sets the current ship's damage % to the level below"
				);

			forcedDamagePercent = Config.Bind(
				"Damage Control",
				"Forced Damage Percent",
				0.0f,
				new ConfigDescription(
					"Current ship's damage level as a percent",
					new AcceptableValueRange<float>(0.0f, 100.0f)
				)
			);

			forceWaterLevel = Config.Bind(
				"Water Control",
				"Force Ship Damage Level",
				false,
				"Sets the current ship's water % to the level below"
			);

			forcedWaterPercent = Config.Bind(
				"Water Control",
				"Forced Water Percent",
				1.0f,
				new ConfigDescription(
					"Current ship's water level as a percent",
					new AcceptableValueRange<float>(0.0f, 100.0f)
				)
			);

			Logger.LogInfo($"Plugin {PLUGIN_GUID} is loaded!");
		}

		private Transform lastBoat = null;
		private BoatDamage damager = null;

		void Update()
		{
			if (lastBoat != GameState.lastOwnedBoat)
			{
				lastBoat = GameState.lastOwnedBoat;
				if (lastBoat != null)
				{
					damager = lastBoat.GetComponentInChildren<BoatDamage>();
					Plugin.forcedDamagePercent.Value = damager.hullDamage;
					Plugin.forcedWaterPercent.Value = damager.waterLevel * 100f;
				}
			}

			if (lastBoat != null)
			{
				if (Plugin.forceDamageLevel.Value)
				{
					damager.hullDamage = Plugin.forcedDamagePercent.Value * 0.01f;
				}
				Plugin.forcedDamagePercent.Value = damager.hullDamage * 100f;

				if (Plugin.forceWaterLevel.Value)
				{
					damager.waterLevel = Plugin.forcedWaterPercent.Value * 0.01f;
				}
				Plugin.forcedWaterPercent.Value = damager.waterLevel * 100f;
			}
		}
	}
}
