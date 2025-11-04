using UnityEngine;

public class EnemyScript : MonoBehaviour
{
    public PlayerData playerData;

    void Update()
    {
        if (Input.GetKeyDown("="))
        {
            playerData.healthInfo++;
        }
        if (Input.GetKeyDown("-"))
        {
            playerData.healthInfo--;
        }
    }
}
