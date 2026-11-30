using System;
using System.Collections.Generic;
using System.Text;

namespace BO157Items.Effect
{
    public class MergeIntoHighestHealthTargetsEffect : EffectSO
    {
        public override bool PerformEffect(CombatStats stats, IUnit caster, TargetSlotInfo[] targets, bool areTargetSlots, int entryVariable, out int exitAmount)
        {
            exitAmount = 0;

            if (targets.Length <= 1)
                return false;

            var mergeData = new Dictionary<EnemySO, List<EnemyCombat>>();

            foreach (var target in targets)
            {
                if (target == null || !target.HasUnit || target.Unit is not EnemyCombat ec || !ec.IsAlive || ec.CurrentHealth <= 0)
                    continue;

                if (!mergeData.TryGetValue(ec.Enemy, out var dat))
                    mergeData[ec.Enemy] = dat = new();

                if (dat.Contains(ec))
                    continue;

                dat.Add(ec);
            }

            foreach (var kvp in mergeData)
            {
                var en = kvp.Key;
                var targettedEnemies = kvp.Value;

                if (en == null || targettedEnemies.Count <= 1)
                    continue;

                var currenthealth = 0;
                var maxhealth = 0;
                var extraabilities = -1;
                var theOne = targettedEnemies.MaxBy(x => x.CurrentHealth).RandomElement();

                foreach (var e in targettedEnemies)
                {
                    if (e == theOne)
                        continue;

                    currenthealth += e.CurrentHealth;
                    maxhealth += e.MaximumHealth;
                    extraabilities += e.SimpleGetStoredValue(LocalPassives.MergedCountSVID) + 1;
                    e.DirectDeath(null, false, out _);
                }

                var merge = LocalPassives.Merged;
                if (!theOne.ContainsPassiveAbility(merge.m_PassiveID))
                    theOne.AddPassiveAbility(merge);

                if (maxhealth > 0)
                    theOne.MaximizeHealth(theOne.MaximumHealth + maxhealth);
                if (currenthealth > 0)
                    theOne.SetHealthTo(theOne.CurrentHealth + currenthealth);
                if(extraabilities > 0)
                {
                    theOne.TryGetStoredData(LocalPassives.MergedCountSVID, out var dat);
                    dat.m_MainData += extraabilities;
                }

                CombatManager.Instance.AddUIAction(new ShowPassiveInformationUIAction(theOne.ID, theOne.IsUnitCharacter, merge.GetPassiveLocData().text, merge.passiveIcon));
                exitAmount += targettedEnemies.Count;
            }
            return exitAmount > 0;
        }

        public static EffectSO Create() => CreateScriptable<MergeIntoHighestHealthTargetsEffect>();
    }
}
