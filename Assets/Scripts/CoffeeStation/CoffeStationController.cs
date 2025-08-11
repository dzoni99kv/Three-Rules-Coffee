using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class CoffeeStationController : MonoBehaviour
{
    [Header("Station")]
    public GameObject stationCanvasRoot;
    public CupMixture cup;

    [Header("Game Over")]
    public GameOverManager gameOver;  
    public float sugarLimit = 15f;  
    public float orderTimeLimit = 30f;

    [Header("UI Buttons")]
    public Button serveButton;

    public enum CoffeeType { Espresso, Latte, Cappuccino, Mocha }

    [Header("Orders")]
    public CoffeeType currentOrder;

    [System.Serializable]
    public class CoffeeRecipe
    {
        public float espressoMl;
        public float milkMl;
        public float sugarGrams;
        public float chocolateGrams;
    }

    [Header("Recipes (targets)")]
    public CoffeeRecipe espressoRecipe   = new CoffeeRecipe { espressoMl = 40, milkMl = 0,   sugarGrams = 5, chocolateGrams = 0  };
    public CoffeeRecipe latteRecipe      = new CoffeeRecipe { espressoMl = 40, milkMl = 150, sugarGrams = 5, chocolateGrams = 0  };
    public CoffeeRecipe cappuccinoRecipe = new CoffeeRecipe { espressoMl = 40, milkMl = 100, sugarGrams = 5, chocolateGrams = 5  };
    public CoffeeRecipe mochaRecipe      = new CoffeeRecipe { espressoMl = 40, milkMl = 100, sugarGrams = 5, chocolateGrams = 10 };

    [Header("Tolerances (± accepted error)")]
    public float tolEspresso = 5f;
    public float tolMilk = 10f;
    public float tolSugar = 2f;
    public float tolChocolate = 2f;

    [Header("Events")]
    public UnityEvent onServeSuccess;
    public UnityEvent onServeFail;

    public void ServeCurrent()
    {
        bool ok = CheckAgainstRecipe(GetRecipe(currentOrder), out float score, out string reason);
        if (ok) { Debug.Log($"SERVE OK, Score {score:0}%"); onServeSuccess?.Invoke(); }
        else    { Debug.Log($"SERVE FAIL: {reason} (Score {score:0}%)"); onServeFail?.Invoke(); }

        if (gameOver) gameOver.StopTimer();
        OpenStation(false);

        FindObjectOfType<TopLeftRestartButton>(true)?.ShowAfterServe();
    }

    void Start()
    {
        if (stationCanvasRoot) stationCanvasRoot.SetActive(false);
    }

    void Update()
    {
        if (serveButton)
        {
            bool ok = CheckAgainstRecipe(GetRecipe(currentOrder), out _, out _);
            serveButton.interactable = ok;
        }

        if (gameOver && !IsGameOverActive() && cup && cup.sugarGrams > sugarLimit)
        {
            gameOver.Trigger($"Too much sugar! (>{sugarLimit:0} g)");
        }
    }

    bool IsGameOverActive()
    {
        return gameOver && gameOver.gameObject.activeInHierarchy &&
               gameOver.panel && gameOver.panel.activeSelf;
    }

    public void OpenStation(bool open)
    {
        if (stationCanvasRoot) stationCanvasRoot.SetActive(open);
        if (open) ResetCup();
    }

    public void LoadOrder(CoffeeType type)
    {
        currentOrder = type;
        ResetCup();
        OpenStation(true);
        if (gameOver) gameOver.StartTimer(orderTimeLimit);
    }

    public void ResetCup()
    {
        if (!cup) return;
        cup.sugarGrams = 0;
        cup.milkMl = 0;
        cup.espressoMl = 0;
        cup.chocolateGrams = 0;
    }

    public CoffeeRecipe GetRecipe(CoffeeType t)
    {
        switch (t)
        {
            case CoffeeType.Espresso:   return espressoRecipe;
            case CoffeeType.Latte:      return latteRecipe;
            case CoffeeType.Cappuccino: return cappuccinoRecipe;
            case CoffeeType.Mocha:      return mochaRecipe;
        }
        return espressoRecipe;
    }

    public bool CheckAgainstRecipe(CoffeeRecipe r, out float scorePercent, out string failReason)
    {
        failReason = "";
        if (!cup) { scorePercent = 0; failReason = "No cup"; return false; }

        bool espressoOK  = Within(cup.espressoMl,      r.espressoMl,      tolEspresso);
        bool milkOK      = Within(cup.milkMl,          r.milkMl,          tolMilk);
        bool sugarOK     = Within(cup.sugarGrams,      r.sugarGrams,      tolSugar);
        bool chocolateOK = Within(cup.chocolateGrams,  r.chocolateGrams,  tolChocolate);

        scorePercent = 100f - (
            PercentError(cup.espressoMl,     r.espressoMl) +
            PercentError(cup.milkMl,         r.milkMl) +
            PercentError(cup.sugarGrams,     r.sugarGrams) +
            PercentError(cup.chocolateGrams, r.chocolateGrams)
        ) / 4f;

        return espressoOK && milkOK && sugarOK && chocolateOK;
    }

    bool Within(float value, float target, float tol)
    {
        return Mathf.Abs(value - target) <= tol;
    }

    float PercentError(float value, float target)
    {
        if (Mathf.Approximately(target, 0f))
            return Mathf.Approximately(value, 0f) ? 0f : 100f;
        return Mathf.Clamp01(Mathf.Abs(value - target) / target) * 100f;
    }
}
