using System.Collections.Generic;
using UnityEngine;

public class CongratsWriting : MonoBehaviour
{
    public List<GameObject> writings;
    private void Start()
    {
        
    }

    private void OnEnable()
    {
        GameEvents.ShowCongratsWritings += ShowCongratsWritings;
    }

    private void OnDisable()
    {
        GameEvents.ShowCongratsWritings -= ShowCongratsWritings;
        
    }

    private void ShowCongratsWritings()
    {
        var index = UnityEngine.Random.Range(0, writings.Count);
        writings[index].SetActive(true);
    }

}
