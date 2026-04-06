using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class HonorCardGame : MonoBehaviour
{
    void Start()
    {
        RunGame();
    }

    void RunGame()
    {
        List<string> suits = new List<string> { "\u2660", "\u2663", "\u2665", "\u2666" }; // ♠ ♣ ♥ ♦
        List<string> ranks = new List<string> { "K", "Q", "J", "A" };

        // Create deck
        List<string> deck = new List<string>();

        foreach (string suit in suits)
        {
            foreach (string rank in ranks)
            {
                deck.Add(rank + suit);
            }
        }

        // Shuffle
        deck = deck.OrderBy(x => Random.value).ToList();

        // Initial hand
        List<string> hand = new List<string>();

        for (int i = 0; i < 4; i++)
        {
            hand.Add(deck[0]);
            deck.RemoveAt(0);
        }

        Debug.Log("I made the initial deck and draw. My hand is: " +
            string.Join(", ", hand));

        while (true)
        {
            var suitGroups = hand.GroupBy(card => card.Last()).ToList();
            bool win = suitGroups.Any(g => g.Count() >= 3);

            if (win)
            {
                Debug.Log("My hand is: " + string.Join(", ", hand) +
                    ". The game is WON.");
                break;
            }

            if (deck.Count == 0)
            {
                Debug.Log("The deck is empty. The game is LOST.");
                break;
            }

            // Discard
            int discardIndex = Random.Range(0, hand.Count);
            string discarded = hand[discardIndex];
            hand.RemoveAt(discardIndex);

            // Draw
            string drawn = deck[0];
            deck.RemoveAt(0);
            hand.Add(drawn);

            Debug.Log($"I discarded {discarded} and drew {drawn}. My hand is: " +
                string.Join(", ", hand) +
                ". This is not a winning hand. I will attempt to play another round.");
        }
    }
}