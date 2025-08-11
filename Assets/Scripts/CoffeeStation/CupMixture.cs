using UnityEngine;

public class CupMixture : MonoBehaviour
{
    [Header("Accumulated amounts")]
    public float sugarGrams;
    public float milkMl;
    public float waterMl;
    public float espressoMl;
    public float chocolateGrams;

    public void AddSugar(float grams)     => sugarGrams += grams;
    public void AddMilk(float ml)         => milkMl += ml;
    public void AddWater(float ml)        => waterMl += ml;
    public void AddEspresso(float ml)     => espressoMl += ml;
    public void AddChocolate(float grams) => chocolateGrams += grams;
}
