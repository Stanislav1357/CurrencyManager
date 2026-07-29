using UnityEngine;

public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager Instance;

    [Header("Экономика")]
    [SerializeField] private float conversionRate = 50f; // 1 кристалл = 50 золота (настраивается в инспекторе)
    private CurrencyData currentData;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadGameData();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Инициализация данных при старте
    private void LoadGameData()
    {
        currentData = SaveSystem.LoadCurrency();
        Debug.Log($"Экономика загружена: Золото {currentData.gold}, Кристаллы {currentData.crystals}");
    }


    // Метод для добавления ЗОЛОТА (игровая активность, квесты)
    public void AddGold(int amount)
    {
        if (amount < 0) return; // Защита от передачи отрицательных значений
        currentData.gold += amount;
        SaveSystem.SaveCurrency(currentData);
        OnCurrencyUpdated(); // Оповещение UI
    }

    // Метод для траты ЗОЛОТА (покупка в обычном магазине)
    public bool SpendGold(int amount)
    {
        if (amount < 0 || currentData.gold < amount)
        {
            Debug.LogWarning("Недостаточно золота!");
            return false;
        }

        currentData.gold -= amount;
        SaveSystem.SaveCurrency(currentData);
        OnCurrencyUpdated();
        return true;
    }

    // Метод для добавления КРИСТАЛЛОВ (вызывается из IAP)
    public void AddCrystals(int amount)
    {
        if (amount < 0) return;
        currentData.crystals += amount;
        SaveSystem.SaveCurrency(currentData);
        OnCurrencyUpdated();
    }

    // Метод для траты КРИСТАЛЛОВ (покупка премиум-скинов)
    public bool SpendCrystals(int amount)
    {
        if (amount < 0 || currentData.crystals < amount)
        {
            Debug.LogWarning("Недостаточно кристаллов!");
            return false;
        }

        currentData.crystals -= amount;
        SaveSystem.SaveCurrency(currentData);
        OnCurrencyUpdated();
        return true;
    }



    // Метод мгновенной конвертации: Кристаллы -> Золото
    public void ConvertCrystalsToGold(int crystalAmount)
    {
        if (currentData.crystals < crystalAmount)
        {
            Debug.LogError("Недостаточно кристаллов для конвертации!");
            return;
        }

        // Снимаем кристаллы
        currentData.crystals -= crystalAmount;

        // Начисляем золото с учетом курса
        int goldReward = Mathf.RoundToInt(crystalAmount * conversionRate);
        currentData.gold += goldReward;

        SaveSystem.SaveCurrency(currentData);
        OnCurrencyUpdated();
        Debug.Log($"Конвертация успешна! -{crystalAmount} кристаллов +{goldReward} золота");
    }



    // Метод вызывается из вашего IAPManager (Проект 1) при успешной покупке
    // Пример: Купил пачку кристаллов, получил кристаллы + бонусное золото
    public void ProcessIAPPurchase(int crystalsReward, int bonusGold = 0)
    {
        if (crystalsReward <= 0) return;

        // Начисляем купленные кристаллы (жесткая валюта)
        currentData.crystals += crystalsReward;

        // Начисляем бонусное золото, если есть (мягкая валюта в подарок)
        if (bonusGold > 0)
        {
            currentData.gold += bonusGold;
        }

        SaveSystem.SaveCurrency(currentData);
        OnCurrencyUpdated();
        Debug.Log($"IAP покупка обработана: +{crystalsReward} кристаллов, +{bonusGold} бонусного золота");
    }

    // Событие для обновления UI (чтобы не связывать напрямую)
    public System.Action OnCurrencyChanged;
    private void OnCurrencyUpdated()
    {
        OnCurrencyChanged?.Invoke();
    }
    
    // Геттеры для UI (чтобы другие скрипты могли прочитать баланс, но не менять его)
    public int Gold => currentData.gold;
    public int Crystals => currentData.crystals;
}