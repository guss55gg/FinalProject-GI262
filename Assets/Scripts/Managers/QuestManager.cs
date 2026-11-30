using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance { get; private set; }

    [System.Serializable]
    public class QuestItem
    {
        public string questTitle = "กำจัดมอนสเตอร์";
        [Min(1)] public int targetKills = 3;

        [Header("UI References")]
        public TMP_Text questText;
        public Button claimButton;
        public TMP_Text claimButtonText;

        [Header("Reward Event")]
        public UnityEvent onClaimReward = new UnityEvent();

        [HideInInspector] public int currentKills;
        [HideInInspector] public bool isClaimed;
    }

    [Header("Quests (3 Quests)")]
    [SerializeField]
    private List<QuestItem> quests = new List<QuestItem>()
    {
        new QuestItem { questTitle = "Defeat 3 Monsters", targetKills = 3 },
        new QuestItem { questTitle = "Defeat 5 Monsters", targetKills = 5 },
        new QuestItem { questTitle = "Defeat 7 Monsters", targetKills = 7 }
    };

    [Header("Button Colors")]
    [SerializeField] private Color inProgressColor = new Color(0.6f, 0.6f, 0.6f, 1f); 
    [SerializeField] private Color readyColor = new Color(1f, 0.8f, 0.2f, 1f);    
    [SerializeField] private Color claimedColor = new Color(0.2f, 0.85f, 0.2f, 1f); 

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        for (int i = 0; i < quests.Count; i++)
        {
            int questIndex = i;
            QuestItem quest = quests[i];

            if (quest.claimButton != null)
            {
                quest.claimButton.onClick.RemoveAllListeners();
                quest.claimButton.onClick.AddListener(() => ClaimQuest(questIndex));
            }

            UpdateQuestUI(quest);
        }
    }

    public void AddKill(int amount = 1)
    {
        foreach (QuestItem quest in quests)
        {
            if (quest.isClaimed)
                continue;

            quest.currentKills += amount;
            UpdateQuestUI(quest);
        }
    }

    public void ClaimQuest(int index)
    {
        if (index < 0 || index >= quests.Count)
            return;

        QuestItem quest = quests[index];

        if (quest.currentKills < quest.targetKills || quest.isClaimed)
            return;

        quest.isClaimed = true;
        quest.onClaimReward.Invoke();
        UpdateQuestUI(quest);
    }

    private void UpdateQuestUI(QuestItem quest)
    {
        int displayKills = Mathf.Min(quest.currentKills, quest.targetKills);

        if (quest.questText != null)
            quest.questText.text = $"{quest.questTitle} ({displayKills}/{quest.targetKills})";

        if (quest.claimButton != null)
        {
            if (quest.isClaimed)
            {
                quest.claimButton.interactable = false;
                SetButtonColor(quest.claimButton, claimedColor);

                if (quest.claimButtonText != null)
                    quest.claimButtonText.text = "Claimed";
            }
            else if (quest.currentKills >= quest.targetKills)
            {
                quest.claimButton.interactable = true;
                SetButtonColor(quest.claimButton, readyColor);

                if (quest.claimButtonText != null)
                    quest.claimButtonText.text = "Claim";
            }
            else
            {
                quest.claimButton.interactable = false;
                SetButtonColor(quest.claimButton, inProgressColor);

                if (quest.claimButtonText != null)
                    quest.claimButtonText.text = "Claim";
            }
        }
    }

    private void SetButtonColor(Button button, Color color)
    {
        if (button.targetGraphic != null)
            button.targetGraphic.color = Color.white;

        ColorBlock colors = button.colors;
        colors.normalColor = color;
        colors.highlightedColor = color;
        colors.pressedColor = color;
        colors.selectedColor = color;
        colors.disabledColor = color;
        button.colors = colors;
    }
}