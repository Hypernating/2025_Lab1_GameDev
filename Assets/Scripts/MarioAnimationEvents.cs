using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MarioAnimationEvents : MonoBehaviour
{
    private PlayerMovement playerMovement;

    void Start()
    {
        // Get the PlayerMovement script from parent
        playerMovement = GetComponentInParent<PlayerMovement>();
    }

    // This function will be called by Animation Events
    public void PlayJumpSound()
    {
        playerMovement.PlayJumpSound();
    }
    public void PlayerDeathImpulse()
    {
        playerMovement.PlayDeathImpulse();
    }
    public void GameOverScene()
    {
        playerMovement.GameOverScene();
    }
}