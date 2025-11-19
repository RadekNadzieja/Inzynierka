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

    private void Start()
    {
        meshGenerator.GenerateChunkParameters(4, 0.2f);
        meshGenerator.ApplyMapSettings();

        biomeManager.GenerateRandomBiomes(meshGenerator.GetMapCorner());
        biomeManager.ApplyBiomeSettings(ref meshGenerator.Chunks);

        meshGenerator.GenerateChunks();
        meshGenerator.ArrangeChunks();
        meshGenerator.RenderChunks();
    }
}
