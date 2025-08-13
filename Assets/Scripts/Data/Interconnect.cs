using UnityEngine;

[CreateAssetMenu(fileName = "NewInterconnect", menuName = "Processor/Interconnect")]
public class Interconnect : ScriptableObject
{
    public string InterconnectName = "Ring Bus";
    
    [Tooltip("Largura de banda total. Afeta a comunicação com a memória.")]
    public float Bandwidth_GBs = 60f;

    [Range(0.5f, 1.0f)]
    public float BandwidthEfficiency = 0.95f;

    [Tooltip("Quão eficientemente o interconector lida com múltiplos núcleos. Valor mais baixo é melhor.")]
    [Range(0.001f, 0.1f)]
    public float ContentionFactor = 0.02f; // Fator de perda de eficiência por núcleo

    [Tooltip("Número máximo de núcleos que esta tecnologia suporta eficientemente.")]
    public int MaxSupportedConnections = 8;
    
    [Header("Custos Físicos")]
    public float Area_mm2 = 10f; // A "fiação" também ocupa espaço!
    public float Power_W = 5f;   // E também consome energia.
}