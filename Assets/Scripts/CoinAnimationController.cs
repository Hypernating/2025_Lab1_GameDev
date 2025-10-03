using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CoinAnimationEvents : MonoBehaviour
{
    private QuestionBoxController questionBoxController;
    // private BrickController brickController;

    void Start()
    {
        // Try to find QuestionBoxController on parent
        questionBoxController = GetComponentInParent<QuestionBoxController>();

        // Try to find BrickController on parent
        // brickController = GetComponentInParent<BrickController>();
    }

    // Called by Animation Event - works for both Question Box and Brick
    public void PlayCoinSound()
    {
        if (questionBoxController != null)
        {
            questionBoxController.PlayCoinSound();
        }
        // else if (brickController != null)
        // {
        //     brickController.PlayCoinCollectSound();
        // }
        else
        {
            Debug.LogWarning("No parent controller found for coin sound!");
        }
    }
}