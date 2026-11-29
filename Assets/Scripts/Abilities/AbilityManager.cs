using DG.Tweening;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;

public class AbilityManager : MonoBehaviour
{
    public AbilityCaster abilityCaster;
    public AbilityStats startAbility;
    [SerializeField] private List<AbilityStats> allAbilities = new List<AbilityStats>();
    [SerializeField] private List<AbilityStats> pickedAbilities;
    [SerializeField] private int numberOfAbilitiesToPick = 4;
    [SerializeField] private List<AbilityStats> AbilitiesToChoose;
    [SerializeField] private int[] abilityLevels;
    [SerializeField] private AbilityCard[] abilityCards = new AbilityCard[4];
    public static AbilityManager instance;
    [System.Serializable]
    class AbilityCard
    {
        public TMP_Text name;
        public TMP_Text description;
        public Image icon;
        public GameObject abilityPanel;
    }
    public void Awake()
    {
        instance = this;
    }
    public void Init()
    {
        abilityCaster = FindFirstObjectByType<AbilityCaster>();
        startAbility = abilityCaster.startAbility;
        SpawnFirstAbility();
        TakeRandomAbilities();
    }
    public void PickAbility(AbilityStats ability)
    {
        pickedAbilities = abilityCaster.ReturnAbilities();
        if (!pickedAbilities.Contains(ability))
        {
            abilityCaster.SpawnAbility(ability);
        }
        allAbilities.Remove(ability);
    }
    public void TakeRandomAbilities()
    {
        List<AbilityStats> combinedAbilities = allAbilities.Concat(pickedAbilities).ToList();
        combinedAbilities = combinedAbilities.Where(ability => ability.abilityData.NextLevelData != null).ToList();
        AbilitiesToChoose.Clear();
        numberOfAbilitiesToPick = math.min(4, combinedAbilities.Count);
        while (AbilitiesToChoose.Count < numberOfAbilitiesToPick && combinedAbilities.Count > 0)
        {
            int randomIndex = UnityEngine.Random.Range(0, combinedAbilities.Count);
            AbilityStats selectedAbility = combinedAbilities[randomIndex];

            if (!AbilitiesToChoose.Contains(selectedAbility))
            {
                AbilitiesToChoose.Add(selectedAbility);
            }

            combinedAbilities.RemoveAt(randomIndex);
        }
    }
    private void SpawnFirstAbility()
    {
        abilityCaster.SpawnAbility(startAbility);
        pickedAbilities = abilityCaster.ReturnAbilities();
    }
    public void ChooseAbility (int index)
    {
        if (AbilitiesToChoose[index].Level == 0)
        {
            PickAbility(AbilitiesToChoose[index]);
        }
        else if (AbilitiesToChoose[index].Level > 0)
        {
            AbilitiesToChoose[index].LevelUpAbiliy();
        }
        TakeRandomAbilities();
    }
    public void HideAbilities()
    {
        foreach (AbilityCard card in abilityCards)
        {
            card.abilityPanel.SetActive(false);
        }
    }
    public void ShowAbilities()
    {
        Debug.Log("показ");
        for (int i = 0; i < AbilitiesToChoose.Count; i++)
        {
            abilityCards[i].abilityPanel.SetActive(true);

            RectTransform panelRect = abilityCards[i].abilityPanel.GetComponent<RectTransform>();
            Vector2 originalPosition = panelRect.anchoredPosition;

            panelRect.anchoredPosition = new Vector2(originalPosition.x, originalPosition.y - 1000f);

            panelRect.DOAnchorPosY(originalPosition.y, 0.5f)
                .SetEase(Ease.OutBack)
                .SetDelay(i * 0.15f)
                .SetUpdate(true);

            abilityCards[i].name.text = AbilitiesToChoose[i].name;
            abilityCards[i].icon.sprite = AbilitiesToChoose[i].icon;

            if (AbilitiesToChoose[i].Level > 0)
            {
                abilityCards[i].description.text = Description(AbilitiesToChoose[i].abilityData, AbilitiesToChoose[i].abilityData.NextLevelData);
            }
            else
            {
                abilityCards[i].description.text = Description(null, AbilitiesToChoose[i].abilityData);
            }
        }

        for (int i = AbilitiesToChoose.Count; i < abilityCards.Length; i++)
        {
            abilityCards[i].abilityPanel.SetActive(false);
        }
    }

    private string Description(AbilityData from, AbilityData to)
    {
        string text = "";
        text += Stat("damage", from == null ? 0 : from.Damage, to.Damage);
        text += Stat("radius", from == null ? 0 : from.Radius, to.Radius);
        text += Stat("speed", from == null ? 0 : from.Speed, to.Speed);
        text += Stat("duration", from == null ? 0 : from.Duration, to.Duration);
        text += Stat("pierce", from == null ? 0 : from.Pierce, to.Pierce);
        text += Stat("shoots", from == null ? 0 : from.Shoots, to.Shoots);
        text += Stat("power", from == null ? 0 : from.Power, to.Power);
        text += Stat("tickRate", from == null ? 0 : from.TickRate, to.TickRate);
        text += Stat("castInterval", from == null ? 0 : from.CastInterval, to.CastInterval);
        return text.TrimEnd('\n');
    }

    private string Stat(string key, float from, float to)
    {
        float delta = to - from;
        if (Mathf.Approximately(delta, 0f)) return "";

        string label = LanguageManager.Instance != null ? LanguageManager.Instance.GetTranslation(key) : key;
        return label + " " + (delta > 0 ? "+" : "") + delta.ToString("0.#") + "\n";
    }
}
