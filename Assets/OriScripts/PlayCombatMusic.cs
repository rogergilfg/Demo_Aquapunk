using UnityEngine;

public class PlayCombatMusic : MonoBehaviour
{

    private LevelManager lm;

    [SerializeField]
    private bool stopMusic;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lm = FindAnyObjectByType<LevelManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {

            if (!stopMusic)
            { 
                AudioManager.instance.PlayMusic(lm.combatMusic, lm.combatMusicVolume);
                
            }
            else
            {
                AudioManager.instance.StopMusic();
            }

            gameObject.SetActive(false);
        }
    }

}
