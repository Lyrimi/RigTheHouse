using System.Collections.Generic;
using UnityEngine;

public class Almighty : PerkBase
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void ApplyStatChangeEffect(ref List<Symbol> gameSymbols)
    {

        base.ApplyStatChangeEffect(ref gameSymbols);

        float highestWeight = 0;
        Symbol hightestSymbol = new();
        int index = -1;

        for (int i = 0; i < gameSymbols.Count; i++)
        {
            var item = gameSymbols[i];
            if (highestWeight < item.Weight || (highestWeight <= item.Weight && hightestSymbol.Value < item.Value))
            {
                highestWeight = item.Weight;
                hightestSymbol = item;
                index = i;

            }
        }

        Symbol jackpot = gameSymbols[2];
        float jWeight = jackpot.Weight;
        jackpot.Weight = hightestSymbol.Weight;
        hightestSymbol.Weight = jWeight;
        gameSymbols[index] = hightestSymbol;
        gameSymbols[2] = jackpot;
    }
}
