using System.Collections.Generic;
using Unity.Mathematics.Geometry;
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

    private List<Vector3> _biomePositions;
    private List<int> _biomeDataIdAssignment;
    
    public List<BiomeData> Biomes;

    private void Awake()
    {
        _biomePositions = new List<Vector3>();
        _biomeDataIdAssignment = new List<int>();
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

                float distanceMagnitude = 1 - Vector3.Distance(position, _biomePositions[closestBiome]) /
                                          Vector3.Distance(position, _biomePositions[secondClosestBiome]);
                float modifierEvaluation = Biomes[_biomeDataIdAssignment[closestBiome]].BiomeStrengthCurve.Evaluate(distanceMagnitude);
                float heightModifier = Biomes[_biomeDataIdAssignment[closestBiome]].HeightModifier * modifierEvaluation;

                chunks[chunkIndex].ModifyVertexHeight(vertexIndex, heightModifier);

                Color vertexColor = Color.Lerp(Biomes[_biomeDataIdAssignment[closestBiome]].Color,
                    Biomes[_biomeDataIdAssignment[secondClosestBiome]].Color, 
                    Mathf.Pow(Vector3.Distance(position, _biomePositions[closestBiome]) / 
                              Vector3.Distance(position, _biomePositions[secondClosestBiome]), blendStrength) / 2);
                
                // todo - implement ability to change colors of the outline
                if (borderOutlines) vertexColor *= distanceMagnitude;
                
                colors.Add(vertexColor);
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
            _biomePositions.Add(v);

            int id = Random.Range(0, Biomes.Count);
            _biomeDataIdAssignment.Add(id);
            
            Debug.Log(v + " / " + id);
        }
    }

    // temp NAPRAWIC!!!
    private (int firstBiome, int secondBiome) GetClosestBiomes(Vector3 position)
    {
        Vector3 flatPosition = new Vector3(position.x, 0, position.z);
        int closestBiome = 0;
        int secondClosestBiome = 0;
        float closestDistance = Mathf.Infinity;
        float secondClosestDistance = Mathf.Infinity;

        Vector3 directionToTargetBiome = _biomePositions[0] - flatPosition;
        float distance = directionToTargetBiome.magnitude;
        closestDistance = distance;
        
        for (int i = 1; i < _biomePositions.Count; i++){
            
            directionToTargetBiome = _biomePositions[i] - flatPosition;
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
    
    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        if (_biomePositions == null) return;

        foreach (Vector3 p in _biomePositions)
        {
            Gizmos.DrawSphere(p + Vector3.up * 10, 1f);
        }
    }

}

[System.Serializable]
public class BiomeData
{
    [SerializeField]
    private Color _color;
    public Color Color => _color;
    
    [SerializeField]
    private float _heightModifier;
    public float HeightModifier => _heightModifier;
    
    [SerializeField]
    private AnimationCurve _biomeStrengthCurve;
    public AnimationCurve BiomeStrengthCurve => _biomeStrengthCurve;
    
    // todo - decorations
}