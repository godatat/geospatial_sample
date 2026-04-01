using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ball : MonoBehaviour
{
    public Color Color;

    private MeshRenderer _renderer;
    private MaterialPropertyBlock propBlock;
    private Rigidbody _rigidbody;

    void Start()
    {
        _rigidbody = GetComponent<Rigidbody>();

        var randomPower = Random.Range(5f, 20f);
        _rigidbody.AddForce(Vector3.down * randomPower, ForceMode.VelocityChange);
   }


   void Update()
    {
        _renderer = GetComponent<MeshRenderer>();
        propBlock = new MaterialPropertyBlock();
        _renderer.GetPropertyBlock(propBlock);
        propBlock.SetColor("_Color", Color);
        _renderer.SetPropertyBlock(propBlock);
    }
}
