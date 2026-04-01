using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum MaterialType
{
    Lit,
    Occlusion
}

public class ModelMatChanger : MonoBehaviour
{
    [SerializeField] private Material _lit;
    [SerializeField] private Material _occlusion;

    public MaterialType Current { get; private set; } = MaterialType.Lit;

    /// <summary>
    /// start
    /// </summary>
    void Start()
    {
        ChangeToLit();
    }

    public void ChangeToOther()
    {
        if (Current == MaterialType.Lit)
        {
            ChangeToOcclusion();
        }
        else
        {
            ChangeToLit();
        }
    }

    public void ChangeToLit()
    {
        Current = MaterialType.Lit;
        ChangeMaterial(transform, _lit);
    }

    public void ChangeToOcclusion()
    {
        Current = MaterialType.Occlusion;
        ChangeMaterial(transform, _occlusion);
    }

    private void ChangeMaterial(Transform parent, Material material)
    {
        foreach (Transform child in parent)
        {
            Renderer renderer = child.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material = material;
            }
            ChangeMaterial(child, material);
        }
    }
}
