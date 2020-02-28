using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 高亮互动
/// </summary>
public class HighLight : MonoBehaviour
{
    public Color color;
    public Renderer meshRendered;

    Color[] originalColors;

    private void Start()
    {
        if (meshRendered==null)
        {
            meshRendered = GetComponent<MeshRenderer>();
        }
       // originalColors = meshRendered.materials.Select(x => x.color).ToArray();
    }


}
