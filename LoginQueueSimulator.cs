using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class LoginQueueSimulator : MonoBehaviour
{
    private string[] firstNames =
    {
        "Adam","Maria","John","Leila","Chris","Sofia","Daniel","Emma",
        "Noah","Olivia","Liam","Ava","Mason","Isabella","Ethan",
        "Mia","James","Charlotte","Lucas","Amelia","Elijah","Harper","Max",
        "Alex","Santiago","Lisette"
    };

    private string[] lastInitials =
    {
        "A","B","C","D","E","F","G","H","I","J","K","L","M",
        "N","O","P","Q","R","S","T","U","V","W","X","Y","Z"
    };

    private Queue<string> loginQueue = new Queue<string>();

    void Start()
    {
        InitializeQueue();

        InvokeRepeating(nameof(AddPlayer), 2f, 3f);
        InvokeRepeating(nameof(LoginPlayer), 4f, 4f);
    }

    string GetRandomPlayerName()
    {
        string first = firstNames[Random.Range(0, firstNames.Length)];
        string initial = lastInitials[Random.Range(0, lastInitials.Length)];
        return $"{first} {initial}.";
    }

    void InitializeQueue()
    {
        int count = Random.Range(4, 7);

        for (int i = 0; i < count; i++)
        {
            loginQueue.Enqueue(GetRandomPlayerName());
        }

        Debug.Log($"Initial login queue created. There are {loginQueue.Count} players in the queue: " +
            string.Join(", ", loginQueue.ToList()));
    }

    void AddPlayer()
    {
        string player = GetRandomPlayerName();
        loginQueue.Enqueue(player);

        Debug.Log($"{player} is trying to login and added to the login queue.");
    }

    void LoginPlayer()
    {
        if (loginQueue.Count > 0)
        {
            string player = loginQueue.Dequeue();
            Debug.Log($"{player} is now inside the game.");
        }
        else
        {
            Debug.Log("Login server is idle. No players are waiting.");
        }
    }
}