using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class CupFollower : MonoBehaviour, IPointerClickHandler
{
    [Header("Refs")]
    public Canvas canvas;
    public CupMixture cup;
    public RectTransform zonesParent;

    [Header("Input")]
    public int pourMouseButton = 1;     
    public bool requireHoldToPour = true;

    [Header("Cup mouth offset (screen pixels)")]
    public Vector2 mouthOffset = new Vector2(0f, 40f);

    [Header("Shake (mouse movement)")]
    public float shakeSensitivity = 100f;  
    public float maxShakePower   = 3f;

    bool holding;
    RectTransform rt;
    Camera uiCam;
    CanvasGroup cg;
    Vector3 prevMouse;
    List<(RectTransform rt, IngredientZone zone)> zones = new();

    void Awake()
    {
        rt = GetComponent<RectTransform>();
        uiCam = (canvas && canvas.renderMode != RenderMode.ScreenSpaceOverlay) ? canvas.worldCamera : null;

        cg = GetComponent<CanvasGroup>();
        if (!cg) cg = gameObject.AddComponent<CanvasGroup>();

        prevMouse = Input.mousePosition;
    }

    void Start()
    {
       
        zones.Clear();
        if (zonesParent)
        {
            var allZones = zonesParent.GetComponentsInChildren<IngredientZone>(true);
            foreach (var z in allZones)
            {
                var zrt = z.GetComponent<RectTransform>();
                if (zrt) zones.Add((zrt, z));
            }
        }
        
        cg.blocksRaycasts = !holding;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;

        holding = !holding;
        cg.blocksRaycasts = !holding; 
        prevMouse = Input.mousePosition;
    }

    void Update()
    {
        if (!holding) return;

        rt.position = Input.mousePosition;

        Vector2 mouthScreen = (Vector2)rt.position + mouthOffset;

        var zone = GetZoneUnder(mouthScreen);
        if (zone == null) { prevMouse = Input.mousePosition; return; }

        bool wantPour = !requireHoldToPour || Input.GetMouseButton(pourMouseButton);
        if (!wantPour) { prevMouse = Input.mousePosition; return; }

        float delta = ((Vector2)Input.mousePosition - (Vector2)prevMouse).magnitude;
        prevMouse = Input.mousePosition;

        float shakePower = Mathf.Clamp(delta / Mathf.Max(1f, shakeSensitivity), 0f, maxShakePower);

        float rate = zone.shakeRate * shakePower + zone.baseRate;
        float amount = rate * Time.deltaTime;
        if (amount <= 0f) return;
        switch (zone.ingredient)
        {
            case IngredientZone.Ingredient.Sugar:     cup.AddSugar(amount); break;
            case IngredientZone.Ingredient.Milk:      cup.AddMilk(amount); break;
            case IngredientZone.Ingredient.Water:     cup.AddWater(amount); break;
            case IngredientZone.Ingredient.Espresso:  cup.AddEspresso(amount); break;
            case IngredientZone.Ingredient.Chocolate: cup.AddChocolate(amount); break;
        }
    }

    IngredientZone GetZoneUnder(Vector2 screenPoint)
    {
        for (int i = 0; i < zones.Count; i++)
        {
            var (zrt, z) = zones[i];
            if (!zrt || !z) continue;
            if (RectTransformUtility.RectangleContainsScreenPoint(zrt, screenPoint, uiCam))
                return z;
        }
        return null;
    }
}
