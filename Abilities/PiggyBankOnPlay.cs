using DiskCardGame;
using InscryptionAPI.Card;
using InscryptionAPI.Helpers;
using InscryptionAPI.RuleBook;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace APIExampleMod.Abilities {
    public class PiggyBankOnPlay : AbilityBehaviour {
        // keep a static reference to our ability's enumeration so we can retrieve it at any time
        public static Ability ID { get; internal set; }
        public override Ability Ability => ID;

        public override bool RespondsToResolveOnBoard() {
            return true;
        }

        public override IEnumerator OnResolveOnBoard() {
            yield return base.PreSuccessfulTriggerSequence();
            yield return new WaitForSeconds(0.2f);
            Singleton<ViewManager>.Instance.SwitchToView(View.Default, false, false);
            yield return new WaitForSeconds(0.25f);
            if (RunState.Run.consumables.Count < 3) {
                RunState.Run.consumables.Add("PiggyBank");
                Singleton<ItemsManager>.Instance.UpdateItems(false);
            }
            else {
                base.Card.Anim.StrongNegationEffect();
                yield return new WaitForSeconds(0.2f);
                Singleton<ItemsManager>.Instance.ShakeConsumableSlots(0f);
            }
            yield return new WaitForSeconds(0.2f);
            yield return base.LearnAbility();
        }
    }

    internal partial class NewAbilities {
        public static void AddPiggyBankOnPlay() {
            PiggyBankOnPlay.ID = AbilityManager.New(
                guid: ExamplePlugin.PluginGuid,
                rulebookName: "Piggy Bank Bearer",
                rulebookDescription: "When [creature] is played, you will receive a Piggy Bank as long as you have less than 3 items.",
                typeof(PiggyBankOnPlay),
                TextureHelper.GetImageAsTexture("piggyBankOnPlay.png", ExamplePlugin.Asm))
                .SetAbilityLearnedDialogue("New abilities?", "I didn't authorise homebrew!") // Leshy dialogue when the ability is learned
                .SetPowerlevel(4)
                .SetItemRedirect("Piggy Bank", "PiggyBank", Color.red) // add hypertext to the rulebook description for the piggy bank item
                .ability;
        }
    }
}
