using System.Collections.Generic;
using UnityEngine;

public class Testing : MonoBehaviour
{
    int[] ints = new int[4] { 4, 20, 60, 100 };
    List<int> intsInnit = new List<int>() { 4, 20, 60, 100 };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for (int x = 0; x < 4; x++)
        {
            Debug.Log(ints[x]);
            Debug.Log(intsInnit[x]);
        }
        
        
        intsInnit.Add(97);
        foreach(int x in intsInnit)
        {
            Debug.Log(x);
        }
        // can be used for AoE Damage
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
