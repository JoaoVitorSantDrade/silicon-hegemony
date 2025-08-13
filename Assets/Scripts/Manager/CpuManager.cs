using System.Collections.Generic;
using UnityEngine;

public class CpuManager : MonoBehaviour
{
    [Header("Biblioteca de Componentes")]
    public List<CoreType> AvailableCoreTypes;
    public List<Interconnect> AvailableInterconnects;
    // Precisamos de referências para as tecnologias de memória para construir caches em tempo de execução.
    public List<MemoryTechnology> AvailableMemoryTechnologies;

    void Start()
    {
        if (AvailableCoreTypes.Count == 0 || AvailableInterconnects.Count < 2 || AvailableMemoryTechnologies.Count == 0)
        {
            Debug.LogError("Listas de componentes precisam ser preenchidas no Inspector!");
            return;
        }

        DesignMonolithCPU(
            AvailableCoreTypes[0], 
            AvailableInterconnects[0], 
            AvailableInterconnects[1],
            AvailableMemoryTechnologies[0] // Usando a primeira tecnologia de memória para o L3
            );
    }
    
    void DesignMonolithCPU(CoreType core, Interconnect ccdBus, Interconnect dieBus, MemoryTechnology l3Tech)
    {
        Debug.Log("--- PROJETANDO CPU COM CACHE EM LISTA ---");

        // --- PROJETO DO CCD 1 ---
        
        // 1. Criamos a lista de caches compartilhados para este CCD
        var ccd1_shared_caches = new List<CacheLevel>
        {
            new CacheLevel // Este é o nosso L3
            {
                LevelName = "L3 Cache",
                Technology = l3Tech,
                Size_kB = 16384, // 16 MB
                HitRate = 0.6f,
                AccessPenalty = 0.4f
            }
        };

        // 2. Criamos a lista de núcleos para este CCD
        var ccd1_cores = new List<CoreType> { core, core, core, core };

        // 3. Instanciamos o CCD, passando a lista de caches compartilhados
        var ccd1 = new ProcessorComplexDesign("CCD-1", ccd1_cores, ccdBus, ccd1_shared_caches);

        // --- AGREGAÇÃO FINAL ---
        var finalChipletLayout = new List<ProcessorComplexDesign> { ccd1 };
        var finalCpu = new ProcessorDesign("ListCache-Sim", finalChipletLayout, dieBus);
        
        LogFinalCpuStats(finalCpu);
    }

    void LogFinalCpuStats(ProcessorDesign design)
    {
        // ... (o código de log não precisa de mudanças) ...
        Debug.Log($"======= STATS FINAIS PARA: {design.ProductName} =======");
        Debug.Log($"Melhor Desempenho Single-Core: {design.SingleCorePerformance:F0} pontos");
        Debug.Log($"Desempenho Multi-Core Total: {design.MultiCorePerformance:F0} pontos");
        Debug.Log($"Demanda de Banda: {design.TotalBandwidthDemand_GBs:F1} GB/s | Banda Efetiva: {design.EffectiveBandwidth_GBs:F1} GB/s");
        Debug.Log($"Fator de Gargalo de Banda: {design.BandwidthThrottleFactor * 100:F1}%");
        Debug.Log($"Consumo Total: {design.TotalPowerDraw_W:F1} W | Área Total do Die: {design.TotalDieArea_mm2:F1} mm²");
        Debug.Log($"Composto por {design.CCDs.Count} chiplet(s).");
        Debug.Log($"===================================================");
    }
}