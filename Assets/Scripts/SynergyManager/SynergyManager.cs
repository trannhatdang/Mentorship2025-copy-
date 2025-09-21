using System;
using System.Collections.Generic;
using CustomObjectPool;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class SynergyManager : MonoBehaviour
{
    [SerializeField] private StatBoostEventChannel _statBoostEventChannel;
    // Singleton instance for easy access
    public static SynergyManager Instance { get; private set; }
    public bool isSpecialEmotion = false;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    // Reference to the PlayableListInforSO to access player and their stats
    [SerializeField] private PlayableListInforSO playableListInforSO;

    // List to keep track of cards played this turn
    private List<CardInfoSO> cardsThisTurn = new List<CardInfoSO>();

    // Event channel to notify when a card is played
    [SerializeField] private VoidEventChannelSO onPlayerBeginTurn;

    private void OnEnable()
    {
        onPlayerBeginTurn.EventChannel += OnPlayerBeginTurn;
    }

    private void OnDisable()
    {
        onPlayerBeginTurn.EventChannel -= OnPlayerBeginTurn;
    }

    // Clear the list of cards at the start of each turn
    private void OnPlayerBeginTurn()
    {
        cardsThisTurn.Clear(); // Clear the list at the start of each turn
        isSpecialEmotion = false;

    }

    // Method to register a card played this turn.
    // When get effect of card, call this method.
    public void RegisterCard(CardInfoSO cardInfo)
    {
        // if (!cardsThisTurn.Contains(cardInfo))
        // {
        // }
        cardsThisTurn.Add(cardInfo);
        CheckSynergies();
    }

    // Method to check for synergies after cards are played
    private void CheckSynergies()
    {
        if (cardsThisTurn.Count < 2)
        {
            return; // Not enough cards to check for synergies
        }
        CheckEmotionSynergy(); // Check for emotion synergies
        CheckStatSynergy(); // Check for stat synergies
    }
    // Check for synergies based on emotions and stats
    private void CheckEmotionSynergy()
    {
        // Group cards by their emotion change
        Dictionary<EmotionState, List<CardInfoSO>> emotionGroups = new Dictionary<EmotionState, List<CardInfoSO>>();
        foreach (var card in cardsThisTurn)
        {
            if (!emotionGroups.ContainsKey(card.emotionChange))
            {
                emotionGroups[card.emotionChange] = new List<CardInfoSO>();
            }
            emotionGroups[card.emotionChange].Add(card);
        }
        foreach (var group in emotionGroups)
        {
            if (group.Value.Count >= 2) // condition for synergy
            {
                // Apply synergy effect for this emotion
                Debug.Log($"Synergy found for emotion: {group.Key}");
                _ = ApplyEmotionSynergy(group.Key, group.Value);
            }
        }
    }

    #region SpecialEmotion
    // Apply the synergy effect for the given emotion
    private async UniTask ApplyEmotionSynergy(EmotionState emotion, List<CardInfoSO> cards)
    {
        try
        {
            isSpecialEmotion = false;

            // Display comboCard UI.
            ComboCardEvent.RaiseEvent(cards.Count);

            // COMBO 3.
            // Check if the total cards are greater than 3 to change to special emotion
            if (cards.Count >= 3)
            {
                isSpecialEmotion = true;
                // Debug.LogError("Special Emotion Synergy Activated!");
                switch (emotion)
                {
                    case EmotionState.Anger:
                        // playableListInforSO.player.cardEffectController.AddEffect(new EmotionLock(EmotionState.Rage, 2));
                        playableListInforSO.player.GetEmotionHandler().ChangeEmotion(EmotionState.Rage);
                        break;
                    case EmotionState.Fear:
                        playableListInforSO.player.GetEmotionHandler().ChangeEmotion(EmotionState.Paranoia);
                        // playableListInforSO.player.cardEffectController.AddEffect(new EmotionLock(EmotionState.Paranoia, 2));
                        break;
                    case EmotionState.Joy:
                        playableListInforSO.player.GetEmotionHandler().ChangeEmotion(EmotionState.Euphoria);
                        // playableListInforSO.player.cardEffectController.AddEffect(new EmotionLock(EmotionState.Euphoria, 2));
                        break;
                    case EmotionState.Sorrow:
                        playableListInforSO.player.GetEmotionHandler().ChangeEmotion(EmotionState.Despair);
                        // playableListInforSO.player.cardEffectController.AddEffect(new EmotionLock(EmotionState.Despair, 2));
                        break;
                    default:
                        Debug.LogWarning("No special emotion for this state");
                        break;
                }
                return;
            }



            // COMBO 2.
            // For all emotion synergies, reduce FP cost by half of total FP cost of all cards
            int totalFPCost = 0;
            foreach (var card in cards)
            {
                totalFPCost += card.fpCost;
            }

            int reducedFPCost = (int)(playableListInforSO.player.fPInforSO.maxFP * 0.3);

            ObjectPoolManager.GetPoolingObject<CombatTextManager>()?.
            // CombatTextManager.Instance?.
            GetCombatTextEffect("FP RESTORE", transform.position);


            await UniTask.Delay(1000, cancellationToken: this.GetCancellationTokenOnDestroy());
            playableListInforSO.player.fPInforSO.OnChangeFPEvent?.Invoke(reducedFPCost);

            // cardsThisTurn.Clear();
        }
        catch (OperationCanceledException)
        {

        }

    }
    #endregion

    // Check for stat synergies based on the cards played this turn
    private void CheckStatSynergy()
    {
        if (cardsThisTurn.Count < 2)
        {
            return; // Not enough cards to check for stat synergies
        }
        // Group cards by their stat boosts
        Dictionary<CharStat, List<CardInfoSO>> statGroups = new Dictionary<CharStat, List<CardInfoSO>>();
        foreach (var card in cardsThisTurn)
        {
            if (card.atkBoost.flatAmount != 0 || card.atkBoost.percentAmount != 0)
            {
                if (!statGroups.ContainsKey(CharStat.ATK))
                {
                    statGroups[CharStat.ATK] = new List<CardInfoSO>();
                }
                statGroups[CharStat.ATK].Add(card);
                continue;
            }
            if (card.defBoost.flatAmount != 0 || card.defBoost.percentAmount != 0)
            {
                if (!statGroups.ContainsKey(CharStat.DEF))
                {
                    statGroups[CharStat.DEF] = new List<CardInfoSO>();
                }
                statGroups[CharStat.DEF].Add(card);
                continue;
            }
            if (card.dodgeBoost.flatAmount != 0 || card.dodgeBoost.percentAmount != 0)
            {
                if (!statGroups.ContainsKey(CharStat.Dodge))
                {
                    statGroups[CharStat.Dodge] = new List<CardInfoSO>();
                }
                statGroups[CharStat.Dodge].Add(card);
                continue;
            }
        }
        foreach (var group in statGroups)
        {
            if (group.Value.Count >= 2) // condition for synergy
            {
                // Apply synergy effect for this stat
                Debug.Log($"Synergy found for stat: {group.Key}");
                ApplyStatSynergy(group.Key);
            }
        }

        // For HP healing synergies, use a separate method
        List<CardInfoSO> healingCards = cardsThisTurn.FindAll(card => card.hpHeal.flatAmount != 0 || card.hpHeal.percentAmount > 0);
        if (healingCards.Count >= 2) // condition for synergy
        {
            Debug.Log("Synergy found for HP healing");
            // ApplyHealingSynergy(healingCards);
        }
    }
    // Apply the synergy effect for HP healing
    private void ApplyHealingSynergy(List<CardInfoSO> healingCards)
    {
        // For HP healing synergies, heal the player an additional of 50% of total healing amount
        float totalHealing = 0;
        foreach (var card in healingCards)
        {
            totalHealing += card.hpHeal.flatAmount != 0 ? card.hpHeal.flatAmount : (int)(card.hpHeal.percentAmount * playableListInforSO.player.hpInforSO.currentHP);
        }
        float healingAmount = totalHealing / 2; // Heal for half of the total healing amount
        playableListInforSO.player.hpInforSO.OnChangeHPEvent?.Invoke(healingAmount);

        cardsThisTurn.Clear();
    }
    // Apply the synergy effect for the given stat
    private void ApplyStatSynergy(CharStat stat)
    {
        // For all stat synergies, increase the stat by 1.5 times of the current stat value (after applying boosts) in the next round
        float totalBoost = 0f;
        switch (stat)
        {
            case CharStat.ATK:
                totalBoost = playableListInforSO.player.charStatSO.GetStat(CharStat.ATK) * 0.5f;
                break;
            case CharStat.DEF:
                totalBoost = playableListInforSO.player.charStatSO.GetStat(CharStat.DEF) * 0.5f;
                break;
            case CharStat.Dodge:
                totalBoost = playableListInforSO.player.charStatSO.GetStat(CharStat.Dodge) * 0.5f;
                break;
        }
        // playableListInforSO.player.charStatSO.SetStatWithRounds(stat, totalBoost, 1); // Apply the boost for 1 round
        _statBoostEventChannel.RaiseEvent(new StatBoost(stat, totalBoost, BoostType.Flat, 1)); // Apply the boost for 1 round

        // cardsThisTurn.Clear();
    }
}
