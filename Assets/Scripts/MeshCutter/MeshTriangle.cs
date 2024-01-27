using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class MeshTriangle
{
    private List<Vector3> _vertices = new List<Vector3>();
    private List<Vector3> _normals = new List<Vector3>();
    private List<Vector2> _uvs = new List<Vector2>();
    private int _submeshIndex;

    public List<Vector3> Vertices
    {
        get => _vertices;
        set => _vertices = value;
    }

    public List<Vector3> Normals
    {
        get => _normals;
        set => _normals = value;
    }

    public List<Vector2> UVs
    {
        get => _uvs;
        set => _uvs = value;
    }

    public int SubmeshIndex
    {
        get => _submeshIndex;
        set => _submeshIndex = value;
    }

    public MeshTriangle(Vector3[] vertices, Vector3[] normals, Vector2[] uvs, int submeshIndex)
    {
        ResetTriangle();

        _vertices.AddRange(vertices);
        _normals.AddRange(normals);
        _uvs.AddRange(uvs);

        _submeshIndex = submeshIndex;
    }

    private void ResetTriangle()
    {
        _vertices.Clear();
        _normals.Clear();
        _uvs.Clear();
        _submeshIndex = 0;
    }
}