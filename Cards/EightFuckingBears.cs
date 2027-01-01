using InscryptionAPI.Card;
namespace APIExampleMod.Cards;

// partial classes are useful for splitting a single class across multiple files
// rather than having all the code be written in a single, uber-long file
internal partial class NewCards {
    public static void AddBears() {
        CardManager.New(
            modPrefix: ExamplePlugin.PluginPrefix, // prefix used to prevent name conflicts between mods
            name: "eight_bears", // internal name used by the game
            displayName: "Eight Fucking Bears", // name shown on the card in-game
            attack: 32, // base attack
            health: 48, // base health
            description: "Holy shit eight fucking bears.") // dialogue the Scrybe says when first encountering this card at a card choice
            .SetBloodCost(3) // costs 3 Blood to play
            .SetCardTemple(CardTemple.Nature) // shows up in Act 1
            .SetRare() // is a Rare card
            .SetPortraitAndEmission("eightfuckingbears.png", "eightfuckingbears_emission.png", ExamplePlugin.Asm)
            .SetOnePerDeck(); // can only have one copy of this card in your deck at once
    }
}