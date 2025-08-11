using UnityEngine;
using UnityEngine.UI;

public class CupHUD : MonoBehaviour
{
    public CupMixture cup;
    [Header("UI Texts (optional any subset)")]
    public Text espressoTxt;
    public Text milkTxt;
    public Text waterTxt;
    public Text sugarTxt;
    public Text chocolateTxt;

    void Update()
    {
        if (!cup) return;
        if (espressoTxt)  espressoTxt.text  = $"Espresso: {cup.espressoMl:0}";
        if (milkTxt)      milkTxt.text      = $"Milk: {cup.milkMl:0}";
        if (waterTxt)     waterTxt.text     = $"Water: {cup.waterMl:0}";
        if (sugarTxt)     sugarTxt.text     = $"Sugar: {cup.sugarGrams:0.0}";
        if (chocolateTxt) chocolateTxt.text = $"Chocolate: {cup.chocolateGrams:0.0}";
    }
}
