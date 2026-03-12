using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TeamSelecter : MonoBehaviour
{
    public Team team;

    void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<FpsController>().SetTeam(team);
        }
    }
}
