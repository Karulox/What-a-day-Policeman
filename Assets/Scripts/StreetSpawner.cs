using UnityEngine;
using System.Collections;

public class StreetSpawner : MonoBehaviour
{
    public GameObject Guno;
    public GameObject Gdos;
    public GameObject Gtres;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
         StartCoroutine(Spawner(Guno, Gdos, Gtres));
         Debug.Log("se inició el spawner");
    }
    private IEnumerator Spawner(GameObject uno, GameObject dos, GameObject tres)
    {
        while (true)
        {
            yield return new WaitForSeconds(0.5f);
            Instantiate(uno);
            yield return new WaitForSeconds(0.5f);
            Instantiate(dos);
            yield return new WaitForSeconds(0.5f);
            Instantiate(dos);
            yield return new WaitForSeconds(0.5f);
            Instantiate(dos);
            yield return new WaitForSeconds(0.5f);
            Instantiate(uno);
            yield return new WaitForSeconds(0.5f);
            Instantiate(dos);
            yield return new WaitForSeconds(0.5f);
            Instantiate(tres);
            yield return new WaitForSeconds(0.5f);
            Instantiate(dos);
             yield return new WaitForSeconds(0.5f);
            Instantiate(uno);
            yield return new WaitForSeconds(0.5f);
            Instantiate(dos);
            yield return new WaitForSeconds(0.5f);
            Instantiate(dos);
            yield return new WaitForSeconds(0.5f);
            Instantiate(dos);

        }
     yield return null;
    }
}
