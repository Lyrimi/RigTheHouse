using System.Collections.Generic;
using UnityEngine;

public class GemUnifciation : PerkBase
{
    [SerializeField] private int[] symbolsToAffect;
    [SerializeField] private int symbolToMimic;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void ApplyStatChangeEffect(ref List<Symbol> gameSymbols)
    {
        // Symbol symbolMimic = gameSymbols[symbolToMimic];

        // for (int i = 0; i < gameSymbols.Count; i++)
        // {
        //     foreach (var item in symbolsToAffect)
        //     {
        //         if (gameSymbols[i].SymbolIndex == item)
        //         {
        //             Symbol symbol = gameSymbols[i];
        //             symbol.SymbolIndex = symbolMimic.SymbolIndex;
        //             gameSymbols[i] = symbol;
        //         }
        //     }
        // }
    }
}
