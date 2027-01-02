using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class BonusManager : MonoBehaviour
{
    public List<GameObject> bonusList;

    private void Start()
    {
        GameEvents.ShowBonusScreen += ShowBonusScreen;
    }

    private void OnDisable()
    {
        GameEvents.ShowBonusScreen -= ShowBonusScreen;
        
    }

    private void ShowBonusScreen(Config.SquareColor color)
    {
        GameObject obj = null;
        
        foreach(var bonus in bonusList)
        {
            var bonusComp = bonus.GetComponent<Bonus>();
            if(bonusComp.color == color)
            {
                obj = bonus;
                bonus.SetActive(true);
            } 
        }
    
        StartCoroutine(DeActivateBonusRoutine(obj));

    }

    private IEnumerator DeActivateBonusRoutine(GameObject obj)
    {
        yield return new WaitForSeconds(2);
        obj.SetActive(false);
    }

}
