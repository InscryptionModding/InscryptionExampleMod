using DiskCardGame;
using InscryptionAPI.Card;
using System.Collections.Generic;

namespace APIExampleMod.Cards {
    internal partial class NewCards {
        public static void ChangeWolf() {
            // add hook to CardManager event to modify the Wolf card
            CardManager.ModifyCardList += delegate (List<CardInfo> allCardsCopy) {
                CardInfo info = allCardsCopy.Find(x => x.name == "Wolf");
                if (info != null) {
                    info.baseAttack = 10; // increase Wolf's attack to 10
                    info.abilities = new() { Abilities.PiggyBankOnPlay.ID }; // change abilities to have our custom sigil
                }
                return allCardsCopy;
            };
        }
    }
}
