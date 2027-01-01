using DiskCardGame;
using EasyFeedback.APIs;
using InscryptionAPI.CardCosts;
using InscryptionAPI.Helpers;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace APIExampleMod.PlayCosts;

// idea taken 100% from Aurora/Greznedge
public class PressureCost : CustomCardCost {
    public const string COST_NAME = "ExampleCost_Pressure";
    public override string CostName => COST_NAME;

    internal static Texture2D[] costTextures;
    internal static Texture2D[] pixelCostTextures;

    public override bool CostSatisfied(int cardCost, PlayableCard playableCard) {
        // cards with this cost can only be played if their presure cost is less than or equal to the current stored pressure
        return cardCost <= PressureResourceManager.Instance.PlayerPressure;
    }

    public override IEnumerator OnPlayed(int cardCost, PlayableCard playableCard) {
        // spend pressure when a card with this cost is successfully played
        yield return PressureResourceManager.Instance.ReducePressure(cardCost);
    }
    // if you try to play card that costs Pressure and you don't have enough,
    // the current Scrybe will say this to inform you
    public override string CostUnsatisfiedHint(int cardCost, PlayableCard playableCard) {
        if (PressureResourceManager.Instance.PlayerPressure == 0) {
            return "You need to wait for the pressure to build up.";
        }
        return "You need " + cardCost + " units of pressure to play this card, but you only have " + PressureResourceManager.Instance.PlayerPressure;
    }

    public override int CostStatPointValue(int cardCost, PlayableCard playableCard) {
        // used by the game to calculate a card's power level based on its cost
        return cardCost;
    }

    public static Texture2D GetCostTextureFunc(int costAmount, CardInfo cardInfo, PlayableCard playableCard) {
        if (costAmount > PressureResourceManager.MAX_PRESSURE) {
            costAmount = PressureResourceManager.MAX_PRESSURE;
        }
        else if (costAmount < 1) {
            return null;
        }
        return costTextures[costAmount - 1];
    }
    public static Texture2D GetPixelCostTextureFunc(int costAmount, CardInfo cardInfo, PlayableCard playableCard) {
        if (costAmount > PressureResourceManager.MAX_PRESSURE) {
            costAmount = PressureResourceManager.MAX_PRESSURE;
        }
        else if (costAmount < 1) {
            return null;
        }
        return pixelCostTextures[costAmount - 1];
    }

    // determines if cards with this cost can be drawn in the opening hand
    public static bool CanbePlayedByTurn2WithHandFunc(int costAmount, CardInfo info, List<CardInfo> cardsInHand) {
        return costAmount <= 2;
    }

    // used for cost choice card rewards, if applicable
    public static int SetCostTierFunc(int amount) {
        return amount * 2;
    }

    internal static void AddPressureCost() {
        // initialise a list of textures to store so we don't need to call TextureHelper.GetImageAsTexture each time
        costTextures = new[] {
            TextureHelper.GetImageAsTexture("pressure_cost_1.png", ExamplePlugin.Asm),
            TextureHelper.GetImageAsTexture("pressure_cost_2.png", ExamplePlugin.Asm),
            TextureHelper.GetImageAsTexture("pressure_cost_3.png", ExamplePlugin.Asm),
            TextureHelper.GetImageAsTexture("pressure_cost_4.png", ExamplePlugin.Asm)
        };
        pixelCostTextures = new[] {
            TextureHelper.GetImageAsTexture("pressure_cost_pixel_1.png", ExamplePlugin.Asm),
            TextureHelper.GetImageAsTexture("pressure_cost_pixel_2.png", ExamplePlugin.Asm),
            TextureHelper.GetImageAsTexture("pressure_cost_pixel_3.png", ExamplePlugin.Asm),
            TextureHelper.GetImageAsTexture("pressure_cost_pixel_4.png", ExamplePlugin.Asm)
        };

        CardCostManager.Register(
            modGUID: ExamplePlugin.PluginGuid,
            costName: COST_NAME,
            costBehaviour: typeof(PressureCost),
            getCostTexture: GetCostTextureFunc,
            getPixelCostTexture: GetPixelCostTextureFunc)
            .SetCanBePlayedByTurn2WithHand(CanbePlayedByTurn2WithHandFunc)
            .SetCostTier(SetCostTierFunc)
            .SetFoundAtChoiceNodes(true, TextureHelper.GetImageAsTexture("pressure_cost_rewardback.png", ExamplePlugin.Asm));
    }
}

// replica of Part3ResourcesManager mirroring how Energy is handled
// for custom resources, a custom class like this is needed in some forme in order to keep track of how much of your resource you have
// look at Patches/PressurePatches to see how this custom manager is added to the game
public class PressureResourceManager : Singleton<PressureResourceManager> {
    public const int MAX_PRESSURE = 4;
    public int PlayerPressure { get; private set; }

    public bool PressureAtMax => PlayerPressure >= MAX_PRESSURE;
    public bool preventNextPressureLoss;

    public IEnumerator Setup() {
        // insert visuals here
        yield break;
    }
    public IEnumerator CleanUp() {
        PlayerPressure = 0;
        preventNextPressureLoss = false;
        // insert visuals here
        yield break;
    }

    public void PreventNextPressureLoss() {
        preventNextPressureLoss = true;
    }

    public IEnumerator ShowRaisePressure(int amount) {
        // insert visuals here
        yield break;
    }
    public IEnumerator ShowReducePressure(int amount) {
        // insert visuals here
        yield break;
    }

    public IEnumerator RaisePressure(int amount) {
        // if pressure is at max and we try to add more, invoke a pressure loss
        if (PressureAtMax && amount > 0) {
            yield return ReducePressure(PlayerPressure);
            yield return LifeManager.Instance.ShowDamageSequence(1, 1, true);
            yield break;
        }
        int newPressureAmount = Mathf.Min(PlayerPressure + amount, MAX_PRESSURE);
        int pressureDifference = newPressureAmount - PlayerPressure;
        if (PlayerPressure != newPressureAmount) {
            PlayerPressure = newPressureAmount;
            yield return ShowRaisePressure(pressureDifference);
        }
    }
    public IEnumerator ReducePressure(int amount) {
        if (preventNextPressureLoss) {
            preventNextPressureLoss = false;
        }
        else {
            int newPressureAmount = Mathf.Max(PlayerPressure - amount, 0);
            int pressureDifference = PlayerPressure - newPressureAmount;
            PlayerPressure = newPressureAmount;
            yield return ShowReducePressure(pressureDifference);
        }
    }
}