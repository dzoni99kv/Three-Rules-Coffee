using UnityEngine;

public class IngredientZone : MonoBehaviour
{
    public enum Ingredient { Sugar, Milk, Water, Espresso, Chocolate }
    public Ingredient ingredient = Ingredient.Sugar;

    [Tooltip("Units per second even without shaking (while holding RMB over this zone).")]
    public float baseRate = 0f;

    [Tooltip("Extra per second per unit of shake power.")]
    public float shakeRate = 8f;
}
