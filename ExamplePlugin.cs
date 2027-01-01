using APIExampleMod.Abilities;
using APIExampleMod.Cards;
using APIExampleMod.PlayCosts;
using BepInEx;
using DiskCardGame;
using HarmonyLib;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace APIExampleMod
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    [BepInDependency("cyantist.inscryption.api", BepInDependency.DependencyFlags.HardDependency)]
    public class ExamplePlugin : BaseUnityPlugin {
        // make public so other mods can easily reference the guid if needed
        public const string PluginGuid = "cyantist.inscryption.apiexamplemod";
        private const string PluginName = "API Example Mod";
        private const string PluginVersion = "2.0.0";

        internal const string PluginPrefix = "api_example_mod";
        internal static Assembly Asm;
        internal static readonly Harmony HarmonyInstance = new(PluginGuid); // for patching

        private void Awake() {
            // use to retrieve embedded resources
            Asm = Assembly.GetExecutingAssembly();

            HarmonyInstance.PatchAll(Asm);

            PressureCost.AddPressureCost();

            // add sigils before cards so our static references are properly initialised
            AddAbilities();
            AddCards();

            StarterDecks.ExampleStartingDeck.Add();

            Logger.LogInfo($"Loaded {PluginName}!");
        }

        private void AddAbilities() {
            NewAbilities.AddPiggyBankOnPlay();
        }
        private void AddCards() {
            NewCards.AddBears();
            NewCards.AddPressureBot();
            NewCards.ChangeWolf();
        }
    }
}
