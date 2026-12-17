using System;
using Unity.VisualScripting;
using UnityEngine;

public class CookieSpawner : ResetableBehaviour
{
    [SerializeField] GameObject cookiePrefab;
    [SerializeField] GameObject superCookiePrefab;
    GridManager gridManager;
    LevelManager levelManager;
    Conf_Cookie conf_Cookie;
    void Start()
    {
        levelManager = GameObject.FindWithTag("LevelManager").GetComponent<LevelManager>();
        conf_Cookie = levelManager.Conf_Cookie;
        gridManager = GridManager.Instance;
        SpawnCookies();
    }

    void SpawnCookies()
    {
        foreach (GridObject gridObj in gridManager.GetGridObjects())
        {
            Vector3 pos = gridManager.GetWorldPos(gridObj.GetCellposition());
            if(gridObj.type == GridObjectType.Path){
                if(conf_Cookie == null) Debug.Log("conf_cookie is null");
                else if (conf_Cookie.SuperCookiePos == null) Debug.Log("SuperCookiePos is null");
                if (conf_Cookie.SuperCookiePos.Contains(pos))
                {
                    GameObject superCookie = Instantiate(superCookiePrefab, pos, Quaternion.identity);
                    superCookie.transform.parent = gameObject.transform;
                    continue;
                }
                GameObject cookie = Instantiate(cookiePrefab, pos, Quaternion.identity);
                cookie.transform.parent = gameObject.transform;
            }
        }
    }

    public override void Reset()
    {
        
    }
    public override void LateReset()
    {
        base.LateReset();
        SpawnCookies();
    }
}
