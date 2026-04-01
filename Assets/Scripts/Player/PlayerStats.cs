using UnityEngine;
using System.Collections.Generic;

namespace HouseOfGains
{
    public class PlayerStats : MonoBehaviour
    {
        public static PlayerStats Instance { get; private set; }

        [Header("Player Info")]
        public string playerName = "Gambler";

        [Header("Active Modifiers")]
        public List<string> activeDrinks = new List<string>();

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void AddDrinkModifier(string drinkName)
        {
            activeDrinks.Add(drinkName);
            Debug.Log($"Player drank {drinkName}.");
        }

        public void ClearModifiers()
        {
            activeDrinks.Clear();
        }
    }
}