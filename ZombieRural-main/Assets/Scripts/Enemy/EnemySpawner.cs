using UnityEngine;
using System.Collections;
using System.Collections.Generic;


public class EnemySpawner : MonoBehaviour
{

    [SerializeField]
    private GameObject ZumbiPrefab;

    [SerializeField]
    private float ZumbiInterval = 3.5f;

    [SerializeField]
    private Transform target; 

    private bool Helicoptero = false;

    void Start()
    {
        StartCoroutine(spawnEnemy(ZumbiInterval, ZumbiPrefab));
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.transform == target)
        {
            Helicoptero = true;
        }
    }

    // Update is called once per frame
    private IEnumerator spawnEnemy(float Interval, GameObject enemy)
    {
        yield return new WaitUntil(() => Helicoptero);
        yield return new WaitForSeconds(Interval);
        GameObject newEnemy = Instantiate(enemy, new Vector3(Random.Range(-5f, 5f), Random.Range(-6f, 6f), 0), Quaternion.identity);


        if (target != null)
        {
            newEnemy.transform.position += target.position;
        }

        StartCoroutine(spawnEnemy(Interval, enemy));
    }
}