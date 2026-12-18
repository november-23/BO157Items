using BepInEx;
using BepInEx.Bootstrap;
using BO157Items.Items;
using BO157Items.Passive;
using BO157Items.ReversePatches;
using BO157Items.StoredValues;
using Grimoire;
using Steamworks;
using System;
using UnityEngine.Rendering.PostProcessing;

namespace BO157Items
{
    [BepInDependency(BrutalAPI.BrutalAPI.GUID)]
    [BepInDependency(PentaclePlugin.MOD_GUID)]
    [BepInDependency(GrimoirePlugin.MOD_GUID)]
    [BepInPlugin(MOD_GUID, MOD_NAME, MOD_VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        public const string MOD_GUID        = "157.Items";
        public const string MOD_NAME        = "157 ITEMS";
        public const string MOD_VERSION     = "0.0.3";
        public const string MOD_PREFIX      = "157Items";

        public static readonly Harmony HarmonyInstance   = new(MOD_GUID);
        public static readonly Assembly ModAssembly      = Assembly.GetExecutingAssembly();
        public static readonly ModProfile Profile        = GenerateProfile();

        public static bool ReversePatchesFinished;

        public void Awake()
        {
            HarmonyInstance.PatchAll();

            LocalPassives.Init();

            TheTideTurner.Init();
            BloodyHacksaw.Init(); // reference
            BloodyHands.Init();
            SquirrelBomb.Init();
            Keyhole.Init();
            BlankPortrait.Init();
            Potential.Init();
            NewtonsApple.Init();
            InterdimensionalShapeshifter.Init();
            Pencil.Init();
            AlmightyBranch.Init();
            //Bait.Init();
            DuctTape.Init();
            ColorSwitch.Init();
            RedButton.Init();
            Knives.Init();
            FramedE.Init();
            Electromagnet.Init();
            Bookmark.Init();
            UnnamedItem1.Init(); // unthemed
            BlankBook.Init();
            WrittenBook.Init();
            Blasphemy.Init();
            RewardMechanism.Init();
            DiceBullets.Init();
            UnnamedItem5.Init(); // unthemed
            DoomsdayClock.Init();
            ImaginaryGun.Init(); // moved to 157fools. remove.
            AbstractSymbols.Init();
            DirtBlock.Init();
            BloodyScales.Init();
            Sawblade.Init();
            TinyFactory.Init();
            EvilRerollItem.Init(); // unthemed
            PetriDish.Init();
            Ringer.Init(); // moved to 157fools. remove.

            /*
             * foggy glasses. shop pool ? coins (implement when i make fog work for partymembers)
             * at the start of each turn apply 1 fog to self. while in fog repeat performed abilities.
             * 
             * idk theming yet. shop pool ? coins
             * repeat performed abilities. 27% chance to break upon activation.
             * OR
             * upon performing an ability, perform a random ability. 27% chance to break upon activation.
             * 
             * idk theming. cheap shop pool or treasure
             * at the end of each turn inflict 1 frail to all enemies
             * 
             * tin foil hat. shop pool 4 coins(?)
             * this party member has unstable as a passive. all damage taken by this party member is now direct.
             */
        }

        public void Start()
        {
            var reversePatchTypes = new Type[]
            {
                typeof(AddNewEnemyOutputReversePatch)
            };

            foreach (var t in reversePatchTypes)
                HarmonyInstance.PatchAll(t);

            ReversePatchesFinished = true;
        }

        private static ModProfile GenerateProfile() => ProfileManager.RegisterMod(MOD_GUID, "");
    }
}
