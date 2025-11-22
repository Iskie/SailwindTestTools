using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Reflection;
using System.Text;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace SailwindTestTools
{
	class DamageController : MonoBehaviour
	{
		
	}

	static class ImpactPatch
	{
		private static FieldInfo rbInfo = AccessTools.Field(typeof(BoatDamage), "rigidbody");

		[HarmonyPatch(typeof(BoatDamage), "Impact")]
		static bool Prefix(BoatDamage __instance, Collider other, float force)
		{
			var rigidbody = (Rigidbody)rbInfo.GetValue(__instance);

			if (other.CompareTag("OceanBottom"))
			{
				Plugin.Logger.Log(LogLevel.All, $"Impact {__instance.name} with {Utils.GetPath(other.transform)} : ocean bottom, no damage");
				return false;
			}
			if (rigidbody.velocity.magnitude < __instance.minimumImpactVelocity)
			{
				Plugin.Logger.Log(LogLevel.All, $"Impact {__instance.name} with {Utils.GetPath(other.transform)} : velocity below threshold, no damage");
				return false;
			}
			if (other.GetComponent<ItemRigidbody>())
			{
				Plugin.Logger.Log(LogLevel.All, $"Impact {__instance.name} with {Utils.GetPath(other.transform)} : ShipItem, no damage");
				return false;
			}
			__instance.hullDamage += force * __instance.impactDamageMult;
			Plugin.Logger.Log(LogLevel.All, $"Impact {__instance.name} with {Utils.GetPath(other.transform)} at v={rigidbody.velocity.magnitude} damage: + {(force * __instance.impactDamageMult)}");
			if (__instance.hullDamage > 1f)
			{
				__instance.hullDamage = 1f;
			}
			return false;
		}
	}


	static class Utils
	{
		static StringBuilder sb = new StringBuilder();
		internal static string GetPath(Transform trans)
		{
			sb.Clear();
			sb.Append($"{trans.name}");
			while (trans.parent != null)
			{
				trans = trans.parent;
				sb.Append($".{trans.name}");
			}
			return sb.ToString();
		}
	}
}
