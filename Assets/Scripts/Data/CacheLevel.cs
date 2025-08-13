using UnityEngine;

[System.Serializable]
public class CacheLevel
{
    [Header("Estrutura Principal")]
    [Tooltip("O número de instruções que podem ser decodificadas por ciclo. Impacto direto no IPC.")]
    public string LevelName = "L1 Cache";
    
    [Tooltip("A tecnologia de memória usada para este cache (ex: um asset de SRAM).")]
    public MemoryTechnology Technology;

    [Tooltip("Tamanho deste nível de cache em Kilobytes (KB).")]
    public int Size_kB = 32;

    [Header("Desempenho")]
    [Tooltip("Chance de encontrar a informação aqui.")]
    [Range(0f, 1f)] public float HitRate = 0.95f;
    [Tooltip("Latência/Penalidade de performance ao acessar este cache.")]
    [Range(0f, 1f)] public float AccessPenalty = 0.05f;

    public float GetArea()
    {
        if (Technology == null) return 0;
        return (Size_kB / 1024f) * Technology.Area_per_MB;
    }
    public float GetPower()
    {
        if (Technology == null) return 0;
        return (Size_kB / 1024f) * Technology.Power_per_MB;
    }
}