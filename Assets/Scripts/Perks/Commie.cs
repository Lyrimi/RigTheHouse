using System.Collections.Generic;
using UnityEngine;

public class Commie : PerkBase
{
    float totalValue = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void ApplyStatChangeEffect(ref List<Symbol> gameSymbols)
    {
        foreach (var item in gameSymbols)
        {
            totalValue += item.Value;
        }
        float average = totalValue / gameSymbols.Count;
        for (int i = 0; i < gameSymbols.Count; i++)
        {
            Symbol symbol = gameSymbols[i];
            symbol.Value = average;
            gameSymbols[i] = symbol;
        }
        base.ApplyStatChangeEffect(ref gameSymbols);
    }
}
