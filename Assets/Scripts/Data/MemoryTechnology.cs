using UnityEngine;

public enum MemoryType { SRAM, DRAM }

[CreateAssetMenu(fileName = "NewMemoryTech", menuName = "Processor/Memory Technology")]
public class MemoryTechnology : ScriptableObject
{
    public string TechName = "14nm High-Performance SRAM";
    public MemoryType Type = MemoryType.SRAM;

    [Header("Atributos Físicos")]
    [Tooltip("Custo em área (mm²) por Megabyte de memória.")]
    [Range(0.001f, 2.0f)] public float Area_per_MB;
    [Tooltip("Consumo base em Watts por Megabyte de memória.")]
    [Range(0.1f, 2.0f)] public float Power_per_MB;
}