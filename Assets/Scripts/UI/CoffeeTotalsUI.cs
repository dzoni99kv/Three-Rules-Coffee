using UnityEngine;
using UnityEngine.UI;

public class CoffeeTotalsUI : MonoBehaviour
{
    public CupMixture cup;

    public Text espressoTxt;
    public Text milkTxt;
    public Text sugarTxt;
    public Text chocolateTxt;

    public CoffeeStationController controller;

    public void ResetCup()
    {
        if (controller) controller.ResetCup();
    }

    void Update()
    {
        if (!cup) return;

        espressoTxt.text  = $"Espresso: {cup.espressoMl:0} ml";
        milkTxt.text      = $"Milk: {cup.milkMl:0} ml";
        sugarTxt.text     = $"Sugar: {cup.sugarGrams:0.0} g";
        chocolateTxt.text = $"Chocolate: {cup.chocolateGrams:0.0} g";
    }
}
