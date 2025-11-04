using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestPrelin : MonoBehaviour
{
    private LineRenderer _lineRenderer;
    //º‰œ∂£¨∆Ωª¨∂»
    private float _a=0.06f;
    public bool UsePrelin;
    // Start is called before the first frame update
    void Start()
    {
        _lineRenderer = GetComponent<LineRenderer>();
        Vector3[] posArr = new Vector3[100];
        float ranX = Random.Range(1, 1000);
        float ranY = Random.Range(1, 1000);
        for (int i = 0; i < 100; i++)
        {
            if (UsePrelin)
            {
                posArr[i] = new Vector3(i * 0.1f, Mathf.PerlinNoise(i * _a + ranX, i * _a + ranY), 0);
            }
            else
                posArr[i] = new Vector3(i * 0.1f, Random.value, 0);
        }
        _lineRenderer.SetPositions(posArr);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
