using UnityEngine;
using UnityEngine.EventSystems;

public class BinClickAnimation : MonoBehaviour, IPointerClickHandler
{
    [Header("Animation")]
    [SerializeField] private Animator animator;
    [SerializeField] private string penguinAnimationName;
    [SerializeField] private string catAnimationName;
    [SerializeField] private string idleAnimationName = "Bin";

    [Header("Character Images")]
    [SerializeField] private GameObject penguinImage;
    [SerializeField] private GameObject catImage;

    private bool isAnimating = false;

    private void Start()
    {
        if (animator == null)
        {
            Debug.LogError("Animator is not assigned.");
            enabled = false;
            return;
        }

        // Ensure both images are visible initially
        if (penguinImage != null)
            penguinImage.SetActive(true);

        if (catImage != null)
            catImage.SetActive(true);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (isAnimating)
            return;

        isAnimating = true;

        // Randomly choose between penguin (0) and cat (1)
        int randomCharacter = Random.Range(0, 2);

        if (randomCharacter == 0)
        {
            // Penguin animation
            if (penguinImage != null)
                penguinImage.SetActive(false);

            animator.Play(penguinAnimationName, 0, 0f);
        }
        else
        {
            // Cat animation
            if (catImage != null)
                catImage.SetActive(false);

            animator.Play(catAnimationName, 0, 0f);
        }
    }

    // Called by an Animation Event at the end of both animations
    public void AnimationFinished()
    {
        animator.Play(idleAnimationName, 0, 0f);

        // Restore both images
        if (penguinImage != null)
            penguinImage.SetActive(true);

        if (catImage != null)
            catImage.SetActive(true);

        isAnimating = false;
    }
}


