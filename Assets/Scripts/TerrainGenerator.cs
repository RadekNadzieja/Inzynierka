using System;
using UnityEngine;

public class TerrainGenerator : MonoBehaviour
{
    private TerrainGenerator _instance;
    public TerrainGenerator Instance { get { return _instance; } }
    
    
    [SerializeField]
    private MeshGenerator meshGenerator;
    [SerializeField]
    private BiomeManager biomeManager;

    [SerializeField]
    private int mapSizePower = 4;
    [SerializeField]
    private float distanceBetweeenVertices = 0.2f;
    

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(this);
        }
        else
        {
            _instance = this;
        }
    }

    // temp
    private void Start()
    {
        meshGenerator.GenerateChunkParameters(mapSizePower, distanceBetweeenVertices);
        meshGenerator.ApplyMapSettings();

        biomeManager.GenerateRandomBiomes(meshGenerator.GetMapCorner());
        biomeManager.ApplyBiomeSettings(ref meshGenerator.Chunks);

        meshGenerator.GenerateChunks();
        meshGenerator.ArrangeChunks();
        meshGenerator.RenderChunks();
    }
}
