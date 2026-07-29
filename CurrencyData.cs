using UnityEngine;

[System.Serializable]
public class CurrencyData
{
    public int gold;
    public int crystals;
}

public static class SaveSystem
{
    private static string SavePath = Application.persistentDataPath + "/currencyData.json";

    public static void SaveCurrency(CurrencyData data)
    {
        string json = JsonUtility.ToJson(data);
        System.IO.File.WriteAllText(SavePath, json);
    }

    public static CurrencyData LoadCurrency()
    {
        if (System.IO.File.Exists(SavePath))
        {
            string json = System.IO.File.ReadAllText(SavePath);
            return JsonUtility.FromJson<CurrencyData>(json);
        }
        // Если сохранения нет, выдаем стартовый баланс
        return new CurrencyData { gold = 100, crystals = 0 };
    }
}
