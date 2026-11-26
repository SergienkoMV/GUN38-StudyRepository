using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VisualUnit : MonoBehaviour
{
    [SerializeField]
    private MeshFilter _mash;
    
    // Start is called before the first frame update
    void Start()
    {
        MeshFilter mash = GetComponentInChildren<MeshFilter>();
        mash = _mash;

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
