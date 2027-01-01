using InscryptionAPI.Card;
namespace APIExampleMod.Cards;

// partial classes are useful for splitting a single class across multiple files
// rather than having all the code be written in a single, uber-long file
internal partial class NewCards {
    public static void AddPressureBot() {
        CardManager.New(
            modPrefix: ExamplePlugin.PluginPrefix, // prefix used to prevent name conflicts between mods
            name: "pressure_bot", // internal name used by the game
            displayName: "Pressured Bot", // name shown on the card in-game
            attack: 2, // base attack
            health: 2, // base health
            description: "My Automaton's looking kinda funny.") // dialogue the Scrybe says when first encountering this card at a card choice
            .SetCustomCost("ExampleCost_Pressure", 2)
            .SetDefaultPart1Card() // shows up in Act 1 at regular card reward nodes
            .SetPortraitAndEmission("pressurebot.png", "pressurebot_emission.png", ExamplePlugin.Asm);
    }
}