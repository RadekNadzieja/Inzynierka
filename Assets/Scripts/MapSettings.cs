using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MapSettings", menuName = "Scriptable Objects/MapSettings")]
public class MapSettings : ScriptableObject
{
    [Header("Main Settings")] 
    [Range(1, 100)]
    public int mapSize = 5;
    public float scalePercent = 0.7f;
    public float depth = 0.1f;
    public float offsetX;
    public float offsetZ;
    public bool generate = false;
    public bool autoGenerate = false;
    public AnimationCurve lodCurve;

    [Header("Octaves Settings")]
    public float heightMassFrequency = 1f;
    public float heightMassAmplitude = 1f;
    public List<Octave> octaves = new();

    [System.Serializable]
    public class Octave
    {
        public float noiseFrequency = 1f;
        public float noiseAmplitude = 1f;
        public float noiseScale = 1f;
    }
    
    public float CalculateHeight(Vector3 position)
    {
        float xCoord = position.x * scalePercent / 100f + offsetX;
        float zCoord = position.z * scalePercent / 100f + offsetZ;
        float yCoord = 0;

        foreach (var o in octaves)
        {
            yCoord += o.noiseAmplitude * Mathf.PerlinNoise(o.noiseFrequency * xCoord, o.noiseFrequency * zCoord);
        }

        yCoord *= heightMassAmplitude * Mathf.PerlinNoise(heightMassFrequency * xCoord, heightMassFrequency * zCoord) * depth;
        /*for (int i = 0; i < 4; i++)
        {
            y += octaveAmplitudes[i] * Mathf.PerlinNoise(octaveFrequencies[i] * xCoord, octaveFrequencies[i] * zCoord) * 4f;
        }

        /*float heightMass = Mathf.PerlinNoise(mapSettings.flatFrequency * xCoord, mapSettings.flatFrequency * zCoord);
        y *= heightMass / 6 * 10f * mapSettings.depth;

        worldPoint.y = y;*/
        
        return yCoord;
    }
}
