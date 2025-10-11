using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] GameObject destroyedVFX;
    [SerializeField] int hitPoints = 3; //Her enemy ship'i için değiştirebiliriz bu sayıyı
    [SerializeField] int scoreValue = 10;
    Scoreboard scoreboard;

    void Start()
    {
        scoreboard = FindFirstObjectByType<Scoreboard>();
    }
    void OnParticleCollision(GameObject other)
    {
        hitPoints--;

        if (hitPoints <= 0)
        {
            ProcesssHit();
        }

    }

    private void ProcesssHit()
    {
        scoreboard.IncreaseScore(scoreValue);
        Instantiate(destroyedVFX, transform.position, Quaternion.identity);
        Destroy(this.gameObject);
    }
}
