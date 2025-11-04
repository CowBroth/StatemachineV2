using System;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public PlayerData playerData;
    void Start()
    {
        print(playerData.nameInfo + playerData.healthInfo + playerData.livesInfo);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
