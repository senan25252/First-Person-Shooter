using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;
using TMPro;

public class GameManager : NetworkBehaviour
{
    [SyncVar(hook = nameof(OnRedScoreChanged))]
    public int RedTeamScore;

    [SyncVar(hook = nameof(OnBlueScoreChanged))]
    public int BlueTeamScore;

    public TextMeshProUGUI RedTeamScoreText;
    public TextMeshProUGUI BlueTeamScoreText;

    public GameObject blueSpawnPoint;
    public GameObject redSpawnPoint; 
    public GameObject defaultSpawnPoint;

    public static GameManager instance;

    void OnEnable()
    {
        instance = this;
    }

    [Command(requiresAuthority = false)]
    public void SetRedScore(int score)
    {
        RedTeamScore = score;
    }

    [Command(requiresAuthority = false)]
    public void SetBlueScore(int score)
    {
        BlueTeamScore = score;
    }


    void OnRedScoreChanged(int o, int n)
    {
        RedTeamScoreText.text = n.ToString();
    }

    void OnBlueScoreChanged(int o, int n)
    {
        BlueTeamScoreText.text = n.ToString();
    }

    void Update() {
        if(isServer)
        {
            Debug.Log("Hi");
        }
    }
}
