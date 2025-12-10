using System.Collections;
using System.Globalization;
using JetBrains.Annotations;
using TMPro;
using UnityEditor.MemoryProfiler;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    
    [SerializeField] private GameObject eggPrefab;
    [SerializeField] private GameObject trashPrefab;

    public TMP_Text scoreText;
    public TMP_Text lives;
    public integers num;
    public int level = 0;
    private float timedelay = 1.5f;
    public int score = 0;
    public int lifecount = 4;
    public int speedmult = 1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        speedmult = 1;
        level = 1;
        num.level = level;

        num.eggAmount = 4;
        StartCoroutine(spawn(num.eggAmount, timedelay));
    }

    // Update is called once per frame
    void Update()
    {
        if (num.eggAmount == 0)
        {
            level++;
            num.level = level;
            num.eggAmount = level * 3;
            StartCoroutine(spawn(num.eggAmount, timedelay));
        }
        scoreText.text = "Score: " + score;
        lives.text = "lives remaining " + lifecount;


        if (lifecount <= 0)
        {
            lives.text = "No more lives remaining";
            SceneManager.LoadScene("SampleScene");
        }
    }




    IEnumerator spawn(int count, float delay)
    {
        for (int i = 0; count > i; i++)
        {
            int scr = scramble();
            if (scr == 1)
            {
                SpawnEgg();
            }
            if (scr == 2)
            {
                SpawnTrash();
            }
            yield return new WaitForSeconds(delay);

        }
        

    }

    public int scramble()
    {
        if (level == 1)
        {
            return 1;
        }


        if (level > 1 && level < 4)
        {
            int early = Random.Range(0, 10);
            if (early < 8)
            {
                return 1;
                speedmult = 2;

            }
            else return 2;
            
        }
        if (level > 4 && level < 8)
        {
            int early = Random.Range(0, 10);
            if (early < 5)
            {
                return 1;
                speedmult = 2;

                
            }
            else return 2;
            
            
        }
        if (level > 8 && level < 15)
        {
            int early = Random.Range(0, 10);
            if (early < 4)
            {
                return 1;
                speedmult = 3;

                
            }
            else return 2;
        }
        
        if (level > 15)
        {
            int early = Random.Range(0, 10);
            if (early < 4)
            {
                return 1;
                speedmult = 4;

                
            }
            else return 2;
        }
        return 1;

    }

    private void SpawnEgg()
    {
        float offset = Random.Range(0f, 1f);
        Vector2 viewportSpawnPosition = Vector2.zero;
        viewportSpawnPosition = new Vector2(offset, 1);
        Vector2 worldSpawnPosition = Camera.main.ViewportToWorldPoint(viewportSpawnPosition);
        GameObject asr = Instantiate(eggPrefab, worldSpawnPosition, Quaternion.identity);
        
    }

    private void SpawnTrash()
    {
        float offset = Random.Range(0f, 1f);
        Vector2 viewportSpawnPosition = Vector2.zero;
        viewportSpawnPosition = new Vector2(offset, 1);
        Vector2 worldSpawnPosition = Camera.main.ViewportToWorldPoint(viewportSpawnPosition);
        GameObject asr = Instantiate(trashPrefab, worldSpawnPosition, Quaternion.identity);
    }
}

