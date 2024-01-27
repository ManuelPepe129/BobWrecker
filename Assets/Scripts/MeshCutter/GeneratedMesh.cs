using System.Collections.Generic;
using UnityEngine;

public class GeneratedMesh
{
    List<Vector3> _vertices = new List<Vector3>();
    List<Vector3> _normals = new List<Vector3>();
    List<Vector2> _uvs = new List<Vector2>();
    List<List<int>> _submeshIndices = new List<List<int>>();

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

    public List<List<int>> SubmeshIndices
    {
        get => _submeshIndices;
        set => _submeshIndices = value;
    }

    public void AddTriangle(MeshTriangle triangle)
    {
        int currentVertexCount = _vertices.Count;

        _vertices.AddRange(triangle.Vertices);
        _normals.AddRange(triangle.Normals);
        _uvs.AddRange(triangle.UVs);

        if (_submeshIndices.Count < triangle.SubmeshIndex + 1)
        {
            for (int i = _submeshIndices.Count; i < triangle.SubmeshIndex + 1; i++)
            {
                _submeshIndices.Add(new List<int>());
            }
        }

        for (int i = 0; i < 3; i++)
        {
            _submeshIndices[triangle.SubmeshIndex].Add(currentVertexCount + i);
        }
    }

    public void AddTriangle(Vector3[] vertices, Vector3[] normals, Vector2[] uvs, int submeshIndex,
        Vector4[] tangents = null)
    {
        int currentVerticeCount = _vertices.Count;

        _vertices.AddRange(vertices);
        _normals.AddRange(normals);
        _uvs.AddRange(uvs);

        if (_submeshIndices.Count < submeshIndex + 1)
        {
            for (int i = _submeshIndices.Count; i < submeshIndex + 1; i++)
            {
                _submeshIndices.Add(new List<int>());
            }
        }

        for (int i = 0; i < 3; i++)
        {
            _submeshIndices[submeshIndex].Add(currentVerticeCount + i);
        }
    }


    public Mesh GetGeneratedMesh()
    {
        Mesh mesh = new Mesh();
        mesh.SetVertices(_vertices);
        mesh.SetNormals(_normals);
        mesh.SetUVs(0, _uvs);
        mesh.SetUVs(1, _uvs);

        mesh.subMeshCount = _submeshIndices.Count;
        for (var i = 0; i < _submeshIndices.Count; i++)
        {
            mesh.SetTriangles(_submeshIndices[i], i);
        }

        return mesh;
    }
}