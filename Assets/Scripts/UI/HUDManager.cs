using Fire_Pixel.Utility;
using TMPro;
using UnityEngine;

/// <summary>MB class responsible for updating the HUD/UI of the game</summary>
public class HUDManager : MonoBehaviour
{
    public static HUDManager Instance { get; private set; }


    [SerializeField] private PlayerUIModule[] modules;
    [SerializeField, InlineSO] private PlayerDataSO[] playerHealthSOs;

    [SerializeField] private TextMeshProUGUI stockWonText;
    [SerializeField] private Animator stockWonAnim;

    [SerializeField] private TextMeshProUGUI matchWonText;
    [SerializeField] private Animator matchWonAnim;


    private void Awake()
    {
        Instance = this;

        PlayerManager.PostPlayersInitialized += () =>
        {
            FighterSettings fighterSettings = GameRules.CombatSettings.Fighter;

            ResetHUD();

            for (int i = 0; i < GlobalGameData.MAX_PLAYERS; i++)
            {
                PlayerUIModule targetUIModule = modules[i];
                PlayerDataSO playerHealth = playerHealthSOs[i];

                targetUIModule.HealthBar.Init(fighterSettings.StartHealth);
                playerHealth.OnHealthChanged += targetUIModule.HealthBar.OnHealthChanged;
                playerHealth.OnFighterDied += AddStock;
            }
        };
    }

    public void ResetHUD()
    {
        for (int i = 0; i < GlobalGameData.MAX_PLAYERS; i++)
        {
            modules[i].Stocks.ResetStocks();
        }
    }

    public void UpdateUI(float deltaTime)
    {
        float globalTime = Time.time;

        for (int i = 0; i < GlobalGameData.MAX_PLAYERS; i++)
        {
            modules[i].HealthBar.OnUpdate(deltaTime, globalTime);
        }
    }

    public void AddStock(byte playerId)
    {
        if (MatchManager.Instance.GameState == GameState.PreGame || MatchManager.Instance.IsMatchRestarting) return;

        if (modules[playerId].Stocks.IsOnLastStock)
        {
            EndGame(playerId);

            modules[playerId].Stocks.AddStock();
            return;
        }

        stockWonText.text = playerId == 0 ? "Blue Won a Stock" : "Red Won a Stock";
        stockWonAnim.CrossFadeInFixedTime("ScaleInPopup", 0);

        modules[playerId].Stocks.AddStock();
    }

    public void EndGame(byte playerId)
    {
        matchWonText.text = playerId == 0 ? "Blue Won the Match" : "Red Won the Match";
        matchWonAnim.CrossFadeInFixedTime("ScaleInPopupLong", 0);

        this.Schedule(MatchManager.Instance.StartMatch, 3);
    }
}


[System.Serializable]
public class PlayerUIModule
{
    public HealthBarUIController HealthBar;
    public StockUIController Stocks;
}