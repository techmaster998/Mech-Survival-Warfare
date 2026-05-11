using System;
using System.Collections.Generic;
using UnityEngine;

public class ObjectSwitch : MonoBehaviour
{
    public BoolsList boolList;
    public List<GameObject> objectsToSwitch = new List<GameObject>();
    public bool collisionBased;

    public void DoThing()
    {
        for (int i = 0; i < objectsToSwitch.Count; i++)
        {
            objectsToSwitch[i].SetActive(boolList.bools[i]);
            this.enabled = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (collisionBased)
            {
                DoThing();
            }
        }
    }

    [Serializable]
    public class BoolsList
    {
        public List<bool> bools = new List<bool>();
    }
}
