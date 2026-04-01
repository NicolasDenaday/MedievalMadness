using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimationEvents : MonoBehaviour
{
    private Player player;

    void Start()
    {
        player = GetComponentInParent<Player>();
    }

    public void DispararFlecha()
    {
        if (player != null)
        {
            player.ShootArrowFromAnimation();
        }
    }
    public void FinishShooting()
    {
        if (player != null)
        {
            player.FinishShooting();
        }
    }
}