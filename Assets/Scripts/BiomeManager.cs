using System.Collections.Generic;
using Unity.Mathematics;
using Unity.Mathematics.Geometry;
using Unity.VisualScripting;
using UnityEngine;
using Random = UnityEngine.Random;

public class BiomeManager : MonoBehaviour
{
    [SerializeField][Range(2, 100)]
    private int biomeAmount = 5;
    [SerializeField][Range(8, 64)]
    private int blendStrength = 16;
    [SerializeField]
    private bool borderOutlines = false;
    [SerializeField]
    private bool blendBiomes = false;
    [SerializeField]
    private bool generateDecorations = true;

    private List<Vector3> biomePositions;
    private List<int> biomeDataIdAssignment;
    
    public List<BiomeData> Biomes;

    private void Awake()
    {
        biomePositions = new List<Vector3>();
        biomeDataIdAssignment = new List<int>();
    }

    // temp
    public void ApplyBiomeSettings(ref List<ChunkData> chunks)
    {
        for (int chunkIndex = 0; chunkIndex < chunks.Count; chunkIndex++)
        {
            List<Color> colors = new List<Color>();
            
            for (int vertexIndex = 0; vertexIndex < chunks[chunkIndex].Vertices.Length; vertexIndex++)
            {
                Vector3 position = chunks[chunkIndex].Vertices[vertexIndex] + chunks[chunkIndex].Position;
                int closestBiome;
                int secondClosestBiome;
                (closestBiome, secondClosestBiome) = GetClosestBiomes(position);

                float distanceMagnitude = 1 - Vector3.Distance(position, biomePositions[closestBiome]) /
                                          Vector3.Distance(position, biomePositions[secondClosestBiome]);
                float modifierEvaluation = Biomes[biomeDataIdAssignment[closestBiome]].BiomeStrengthCurve.Evaluate(distanceMagnitude);
                float heightModifier = Biomes[biomeDataIdAssignment[closestBiome]].HeightModifier * modifierEvaluation;

                chunks[chunkIndex].ModifyVertexHeight(vertexIndex, heightModifier);

                Color vertexColor;
                if (blendBiomes)
                {
                    // temp
                    vertexColor = Color.Lerp(Biomes[biomeDataIdAssignment[closestBiome]].Color,
                        Biomes[biomeDataIdAssignment[secondClosestBiome]].Color, 
                        Mathf.Pow(Vector3.Distance(position, biomePositions[closestBiome]) / 
                                  Vector3.Distance(position, biomePositions[secondClosestBiome]), blendStrength) / 2);
                }
                else
                {
                    vertexColor = Biomes[biomeDataIdAssignment[closestBiome]].Color;
                }
                
                
                // todo - changing colors of the outline
                if (borderOutlines) vertexColor *= distanceMagnitude;
                
                colors.Add(vertexColor);
                
                if (!generateDecorations) continue;
                
                if (!Biomes[biomeDataIdAssignment[closestBiome]].GenerateDecorations 
                    || Biomes[biomeDataIdAssignment[closestBiome]].BiomeDecorations.Count == 0) continue;

                // todo - make decoration list apply
                // temp - expensive rand
                if (Random.Range(0f, 100f) <= Biomes[biomeDataIdAssignment[closestBiome]].DecorationChance)
                {
                    var go = Instantiate(Biomes[biomeDataIdAssignment[closestBiome]].BiomeDecorations[0], 
                        position + new Vector3(0, heightModifier, 0), quaternion.identity);
                }
            }
            
            chunks[chunkIndex].SetColors(colors.ToArray());
        }
    }
    
    // temp
    public void GenerateRandomBiomes(Vector3 mapCorner)
    {
        float min = mapCorner.x;
        float max = -mapCorner.x;

        for (int i = 0; i < biomeAmount; i++)
        {
            Vector3 v = new Vector3(Random.Range(min, max), 0 , Random.Range(min, max));
            biomePositions.Add(v);

            int id = Random.Range(0, Biomes.Count);
            biomeDataIdAssignment.Add(id);
            
            //Debug.Log(v + " / " + id);
        }
    }
    
    private (int firstBiome, int secondBiome) GetClosestBiomes(Vector3 position)
    {
        Vector3 flatPosition = new Vector3(position.x, 0, position.z);
        int closestBiome = 0;
        int secondClosestBiome = 0;
        float closestDistance = Mathf.Infinity;
        float secondClosestDistance = Mathf.Infinity;

        Vector3 directionToTargetBiome = biomePositions[0] - flatPosition;
        float distance = directionToTargetBiome.magnitude;
        closestDistance = distance;
        
        for (int i = 1; i < biomePositions.Count; i++){
            
            directionToTargetBiome = biomePositions[i] - flatPosition;
            distance = directionToTargetBiome.magnitude;

            if (distance < closestDistance)
            {
                secondClosestDistance = closestDistance;
                secondClosestBiome = closestBiome;
                closestDistance = distance;
                closestBiome = i;
            } else if (distance < secondClosestDistance)
            {
                secondClosestDistance = distance;
                secondClosestBiome = i;
            }
        }
        
        return (closestBiome, secondClosestBiome);
    }
    
    // temp
    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        if (biomePositions == null) return;

        foreach (Vector3 p in biomePositions)
        {
            Gizmos.DrawSphere(p + Vector3.up * 10, 1f);
        }
    }

}

[System.Serializable]
public class BiomeData
{
    [SerializeField]
    private Color color;
    public Color Color => color;
    
    [SerializeField]
    private float heightModifier;
    public float HeightModifier => heightModifier;
    
    [SerializeField]
    private AnimationCurve biomeStrengthCurve;
    public AnimationCurve BiomeStrengthCurve => biomeStrengthCurve;

    [SerializeField]
    private bool generateDecorations;
    public bool GenerateDecorations => generateDecorations;
    
    [SerializeField][Range(0, 1)]
    private float decorationChance;
    public float DecorationChance => decorationChance;
    
    [SerializeField]
    private List<GameObject> biomeDecorations;
    public List<GameObject> BiomeDecorations => biomeDecorations;
}