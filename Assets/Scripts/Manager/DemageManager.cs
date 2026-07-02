using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;


public enum DiceType
{
    attackDice,
    damageDice,
    d20Dice
}

public class DiceResult
{
    public int totalValue;
    public bool criticalHit;
    public bool criticalMiss;
    public string logText;
}


public class DemageManager : MonoBehaviour
{
     private static DemageManager instance;
    public static DemageManager Instance => instance;

    private void Awake() => instance = this;

    public IEnumerator RollDice(DiceType type, int diceCount, int diceSides, Dictionary<string, int> modifiers, Sprite bustPortrait, Action<DiceResult> callback)
    {
        DiceResult result = new DiceResult();

        if (type == DiceType.attackDice || type == DiceType.d20Dice)
        {
            // 保留攻击检定的d20骰子
            int baseRoll = Random.Range(1, 21);
            
            if (baseRoll == 20)
            {
                result.totalValue = baseRoll;
                result.criticalHit = true;
                result.logText = type == DiceType.attackDice 
                    ? $"{baseRoll}(暴击)" 
                    : $"{baseRoll}(成功)";
            }
            else if (baseRoll == 1)
            {
                result.totalValue = baseRoll;
                result.criticalMiss = true;
                result.logText = type == DiceType.attackDice 
                    ? $"{baseRoll}(未命中)" 
                    : $"{baseRoll}(失败)";
            }
            else
            {
                int total = baseRoll;
                foreach (var modifierValue in modifiers.Values)
                {
                    total += modifierValue;
                }
                result.totalValue = total;
                result.logText = $"{total}";
            }
        }
        else if (type == DiceType.damageDice)
        {
            // 改为固定值加浮动值
            int baseDamage = diceCount;
            float variancePercent = diceSides / 100f;
            
            // 计算浮动范围
            float variance = baseDamage * variancePercent;
            float minDamage = baseDamage - variance;
            float maxDamage = baseDamage + variance;
            
            // 随机伤害值
            int damage = Mathf.RoundToInt(Random.Range(minDamage, maxDamage));
            
            // 应用修饰符
            int total = damage;
            foreach (var modifierValue in modifiers.Values)
            {
                total += modifierValue;
            }
            
            result.totalValue = total;
            result.logText = $"{total}";
        }

        // 直接返回结果，不显示骰子动画
        yield return null;
        callback?.Invoke(result);
    }
}
