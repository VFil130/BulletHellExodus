using System.Collections.Generic;
using System.Xml;
using UnityEngine;

public class LanguageManager : MonoBehaviour
{
    public static LanguageManager Instance;

    [System.Serializable]
    public class Translation
    {
        public string key;
        public string russian;
        public string english;
    }

    private Dictionary<string, Translation> translations = new Dictionary<string, Translation>();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadTranslations();
            LoadLanguage();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetLanguage(int languageIndex)
    {
        PlayerPrefs.SetInt("Language", languageIndex);
        ApplyLanguage();
    }

    void LoadLanguage()
    {
        if (!PlayerPrefs.HasKey("Language"))
        {
            PlayerPrefs.SetInt("Language", 0);
        }
        ApplyLanguage();
    }

    void LoadTranslations()
    {
        TextAsset xmlFile = Resources.Load<TextAsset>("Translations");
        if (xmlFile == null)
        {
            Debug.LogError("Translations.xml not found in Resources!");
            return;
        }

        XmlDocument xmlDoc = new XmlDocument();
        xmlDoc.LoadXml(xmlFile.text);

        foreach (XmlNode node in xmlDoc.SelectNodes("//translation"))
        {
            Translation translation = new Translation();
            translation.key = node.Attributes["key"].Value;
            translation.russian = node.Attributes["russian"].Value;
            translation.english = node.Attributes["english"].Value;
            translations[translation.key] = translation;
        }
    }

    void ApplyLanguage()
    {
        LocalizedText[] allTexts = FindObjectsOfType<LocalizedText>();
        foreach (LocalizedText text in allTexts)
        {
            text.UpdateText(PlayerPrefs.GetInt("Language"));
        }
    }

    public string GetTranslation(string key, int languageIndex)
    {
        Translation translation;
        if (!translations.TryGetValue(key, out translation))
        {
            return $"[{key}]";
        }

        return languageIndex == 0 ? translation.russian : translation.english;
    }

    public string GetTranslation(string key)
    {
        return GetTranslation(key, PlayerPrefs.GetInt("Language"));
    }
}
