using System;
using System.Collections.Generic;
using UnityEngine;

public class MeshGenerator : MonoBehaviour
{
    public List<ChunkData> Chunks;
    public List<GameObject> ChunkGameObjects;
    
    [SerializeField]
    private GameObject chunkPrefab;
    [SerializeField]
    private MapSettings mapSettings;
    
    private int totalLoDs;
    private Vector3 farthestPoint;

    private void Awake()
    {
        Chunks = new List<ChunkData>();
        ChunkGameObjects = new List<GameObject>();
    }
    
    // temp
    private void Update()
    {
        if (mapSettings.autoGenerate)
        {
            ApplyMapSettings();
            RenderChunks();
        }

        if (mapSettings.generate)
        {
            ApplyMapSettings();
            RenderChunks();
            mapSettings.generate = false;
        }
        
    }

    public void ApplyMapSettings()
    {
        for (int chunkIndex = 0; chunkIndex < Chunks.Count; chunkIndex++)
        {
            for (int vertexIndex = 0; vertexIndex < Chunks[chunkIndex].Vertices.Length; vertexIndex++)
            {
                var newVector = new Vector3(Chunks[chunkIndex].Vertices[vertexIndex].x + Chunks[chunkIndex].Position.x,
                    Chunks[chunkIndex].Vertices[vertexIndex].y + Chunks[chunkIndex].Position.y,
                    Chunks[chunkIndex].Vertices[vertexIndex].z + Chunks[chunkIndex].Position.z);
                
                Chunks[chunkIndex].SetVertexHeight(vertexIndex, mapSettings.CalculateHeight(newVector));
            }
        }
    }

    public void ArrangeChunks()
    {
        for (int i = 0; i < Chunks.Count; i++)
        {
            ChunkGameObjects[i].transform.SetParent(transform);
            ChunkGameObjects[i].transform.localPosition = Chunks[i].Position;
            ChunkGameObjects[i].GetComponent<MeshRenderer>().enabled = true;
        }
    }
    
    public void GenerateChunks()
    {
        foreach (var c in Chunks)
        {
            var newChunkGo = Instantiate(chunkPrefab, transform.position, Quaternion.identity);
            ChunkGameObjects.Add(newChunkGo);
        }
    }
    
    public void GenerateChunkParameters(int sizePower, float distanceBetweenVertices)
    {
        var mapRadius = mapSettings.mapSize;
        
        farthestPoint = new Vector3((int)Math.Pow(2, sizePower) * distanceBetweenVertices * (mapRadius - 1), 0,
            (int)Math.Pow(2, sizePower) * distanceBetweenVertices * (mapRadius - 1));
        totalLoDs = sizePower;

        for (int y = 1 - mapRadius; y < mapRadius; y++)
        {
            for (int x = 1 - mapRadius; x < mapRadius; x++)
            {
                ChunkData newChunkData = new();
                var position = new Vector3((int)Math.Pow(2, sizePower) * distanceBetweenVertices * x, 0,
                    (int)Math.Pow(2, sizePower) * distanceBetweenVertices * y);
                
                newChunkData.SetValues(CalculateVertices(sizePower, distanceBetweenVertices), CalculateTriangles(sizePower),
                    position);
                
                Chunks.Add(newChunkData);
            }
        }
    }

    public Vector3 GetMapCorner()
    {
        return Chunks[0].Vertices[0] + Chunks[0].Position;
    }

    public void RenderChunks()
    {
        for (int chunkIndex = 0; chunkIndex < Chunks.Count; chunkIndex++)
        {
            Mesh mesh = ChunkGameObjects[chunkIndex].GetComponent<MeshFilter>().mesh;
            
            var inverseLerp = Mathf.InverseLerp(0, Vector3.Distance(Vector3.zero, farthestPoint),
                Vector3.Distance(Vector3.zero, Chunks[chunkIndex].Position));
            var evalutaion = mapSettings.lodCurve.Evaluate(inverseLerp);
            var levelAssignment = Mathf.Clamp(Mathf.RoundToInt(evalutaion * (totalLoDs - 1)), 0, totalLoDs - 1);
            
            mesh.Clear();
            mesh.vertices = Chunks[chunkIndex].Vertices;
            mesh.triangles = Chunks[chunkIndex].Triangles[levelAssignment];
            mesh.colors = Chunks[chunkIndex].Colors;
            mesh.RecalculateNormals();
        }
    }
    
    private Vector3[] CalculateVertices(int sizePower, float distanceBetweenVertices)
    {
        int vertexSide = (int)Math.Pow(2, sizePower) + 1;
        int vertexSize = (int)Math.Pow(vertexSide, 2);
        Vector3[] vertices = new Vector3[vertexSize];
        int positionOffset = (vertexSide - 1) / 2;

        for (int y = 0; y < vertexSide; y++)
        {
            for (int x = 0; x < vertexSide; x++)
            {
                vertices[y * vertexSide + x] = new Vector3((x - positionOffset) * distanceBetweenVertices, 0, 
                    (y - positionOffset) * distanceBetweenVertices);
            }
        }

        return vertices;
    }

    private List<int[]> CalculateTriangles(int sizePower)
    {
        List<int[]> trianglesLoDs = new List<int[]>();
        
        for (int resolutionPower = sizePower; resolutionPower > 0; resolutionPower--)
        {
            int triangleSide = (int)Math.Pow(2, resolutionPower);
            int triangleSize = 6 * (int)Math.Pow(triangleSide, 2);
            int[] triangles = new int[triangleSize];
            int verticesSkip = (int)Math.Pow(2, sizePower - resolutionPower);
            int rowSkip = ((int)Math.Pow(2, sizePower) + 1) * verticesSkip;
        
            for (int y = 0; y < triangleSide; y++)
            {
                for (int x = 0; x < triangleSide; x++)
                {
                    var xSkip = x * verticesSkip;
                    var triangleIndex = (y * triangleSide + x) * 6;
                
                    triangles[triangleIndex] = y * rowSkip + xSkip;
                    triangles[triangleIndex + 1] = (y + 1) * rowSkip + xSkip;
                    triangles[triangleIndex + 2] = y * rowSkip + xSkip + verticesSkip;
                
                    triangles[triangleIndex + 3] = y * rowSkip + xSkip + verticesSkip;
                    triangles[triangleIndex + 4] = (y + 1) * rowSkip + xSkip;
                    triangles[triangleIndex + 5] = (y + 1) * rowSkip + xSkip + verticesSkip;
                }
            }
            
            trianglesLoDs.Add(triangles);
        }
        
        return trianglesLoDs;
    }
}

public class ChunkData
{
    private Vector3 position;
    public Vector3 Position => position;
    
    private Vector3[] vertices;
    public Vector3[] Vertices => vertices;
    
    private Color[] colors;
    public Color[] Colors => colors;
    
    private List<int[]> triangles;
    public List<int[]> Triangles => triangles;

    public void SetValues(Vector3[] vertices, List<int[]> triangles, Vector3 position)
    {
        this.vertices = vertices;
        this.triangles = triangles;
        this.position = position;
    }

    public void SetColors(Color[] colors)
    {
        this.colors = colors;
    }

    public void SetVertexHeight(int vertexIndex, float height)
    {
        vertices[vertexIndex].y = height;
    }

    public void ModifyVertexHeight(int vertexIndex, float heightModifier)
    {
        vertices[vertexIndex].y += heightModifier;
    }
}