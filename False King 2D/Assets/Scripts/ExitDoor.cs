using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; //using it for scene management
using UnityStandardAssets.CrossPlatformInput;

public class ExitDoor : MonoBehaviour
{

    [SerializeField] AudioClip openingDoorSFX, closingDoorSFX;
    [SerializeField] float secondsToLoad = 2f;

    Animator myAnimator; // found once, reused
    Player playerInRange; // the player, only while standin at this door
    int playerColliders; // the player has has 2 colliders

    bool isLoading = false;

    private void Start()
    {
        myAnimator = GetComponent<Animator>();
    }

    private void Update()
    {
        if (playerInRange == null || isLoading) { return; }
        {
            if (CrossPlatformInputManager.GetButtonUp("Vertical"))
            {
                isLoading = true;
                playerInRange.doorIn();
                StartLoadingNextLevel();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Player player = collision.GetComponent<Player>();
        if (player == null) { return; } // ignore enemies and anything else

        playerInRange = player;
        playerColliders++;

        if(playerColliders == 1)
        {
            myAnimator.SetTrigger("Open");
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.GetComponent<Player>() == null) { return; }

        playerColliders--;

        if (playerColliders <= 0)
        {
            playerColliders = 0;
            playerInRange = null;
            myAnimator.SetTrigger("Close");
        }
    }

    // method to load next level, using scene manager
    public void StartLoadingNextLevel()
    {
        StartCoroutine(LoadCloseAnimation());
        StartCoroutine(LoadNextLevel());
    }

    // ---- for door time closure ----
    IEnumerator LoadCloseAnimation()
    {
        float secondsToAnimate = secondsToLoad - 1;
        yield return new WaitForSeconds(secondsToAnimate);
        GetComponent<Animator>().SetTrigger("Close");
    }

    IEnumerator LoadNextLevel()
    {
        yield return new WaitForSeconds(secondsToLoad);
        //using "var" will make it change depending on which variable its given
        var currentSceneIndex = SceneManager.GetActiveScene().buildIndex;

        var nextScene = currentSceneIndex + 1;

        if (nextScene < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextScene);
        }
        else
        {
            FindObjectOfType<GameSession>().ResetValues();
            SceneManager.LoadScene(0); // Main Menu
        }
    }

    void PlayOpeningDoorSFX()
    {
        AudioSource.PlayClipAtPoint(openingDoorSFX, Camera.main.transform.position);
    }

    void PlayClosingDoorSFX()
    {
        AudioSource.PlayClipAtPoint(closingDoorSFX, Camera.main.transform.position);
    }
}
