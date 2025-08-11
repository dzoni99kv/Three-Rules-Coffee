using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CoffeeRequirementsUI : MonoBehaviour
{
    public CoffeeStationController controller;

    public TextMeshProUGUI espressoTxt;
    public TextMeshProUGUI milkTxt;
    public TextMeshProUGUI sugarTxt;
    public TextMeshProUGUI chocolateTxt;

    void Update()
    {
        if (!controller) return;
        var recipe = controller.GetRecipe(controller.currentOrder);

        espressoTxt.text  = $"Espresso: {recipe.espressoMl:0} ml";
        milkTxt.text      = $"Milk: {recipe.milkMl:0} ml";
        sugarTxt.text     = $"Sugar: {recipe.sugarGrams:0.0} g";
        chocolateTxt.text = $"Chocolate: {recipe.chocolateGrams:0.0} g";
    }
}
