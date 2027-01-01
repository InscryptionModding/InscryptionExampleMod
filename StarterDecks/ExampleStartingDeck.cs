using InscryptionAPI.Ascension;
using InscryptionAPI.Helpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace APIExampleMod.StarterDecks;


internal class ExampleStartingDeck {
    public static void Add() {
        StarterDeckManager.New(
            pluginGuid: ExamplePlugin.PluginGuid,
            title: "Example Deck",
            TextureHelper.GetImageAsTexture("deck_icon.png", ExamplePlugin.Asm),
            new string[] {
                "Squirrel",
                "api_example_mod_pressure_bot",
                "api_example_mod_eight_bears"
            },
            unlockLevel: 0);
    }
}
