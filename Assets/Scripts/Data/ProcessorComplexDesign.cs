// Dentro de Assets/Scripts/ProcessorDesign.cs

using UnityEngine;
using System.Linq;
using System.Collections.Generic;

[System.Serializable]
public class ProcessorComplexDesign
{
    public string CcdName;
    public List<CoreType> Cores;
    public Interconnect CcdInterconnect;

    [Header("Recursos Compartilhados do CCD")]
    public List<CacheLevel> SharedCaches;

    public float SingleCorePerformance;
    public float MultiCorePerformance;
    public float TotalPowerDraw_W;
    public float TotalDieArea_mm2;
    public float ExternalBandwidthDemand_GBs;
    // Construtor
    public ProcessorComplexDesign(string name, List<CoreType> coreList, Interconnect interconnect, List<CacheLevel> sharedCaches)
    {
        CcdName = name;
        Cores = coreList;
        CcdInterconnect = interconnect;
        SharedCaches = sharedCaches;

        CalculateCCDMetrics();
    }

    public void CalculateCCDMetrics()
    {
        if (Cores == null || Cores.Count == 0 || CcdInterconnect == null) return;

        // Antes de tudo, garantimos que as métricas de cada tipo de núcleo estão calculadas.
        foreach (var core in Cores)
        {
            core.CalculateCoreMetrics();
        }

        float internalBandwidthDemand = Cores.Sum(core => core.BandwidthRequirement_GBs);
        // Fator de alívio agora itera pelos caches compartilhados (L3, L4...)
        float sharedCacheAlleviationFactor = 0f;
        float remainingMissRate = 1.0f;
        foreach (var cache in SharedCaches)
        {
            if (cache == null || cache.Technology == null) continue;

            sharedCacheAlleviationFactor += remainingMissRate * cache.HitRate;
            remainingMissRate *= (1 - cache.HitRate);
        }
        ExternalBandwidthDemand_GBs = internalBandwidthDemand * (1.0f - sharedCacheAlleviationFactor);


        // --- CÁLCULO DA ÁREA TOTAL DO DIE ---
        // A área total é a soma da área de TODOS os núcleos + a área do L3 + a área do Interconector.
        float allCoresArea = Cores.Sum(core => core.CoreArea_mm2);
        float sharedCachesArea = SharedCaches.Sum(c => (c != null && c.Technology != null) ? c.GetArea() : 0);
        TotalDieArea_mm2 = allCoresArea + sharedCachesArea + CcdInterconnect.Area_mm2;
        // Agora, um CPU de 6 núcleos "grandes" (14nm) pode ser maior que um de 12 núcleos "pequenos" (7nm).

        // --- CÁLCULO DA POTÊNCIA TOTAL ---
        float allCoresPower = Cores.Sum(core => core.CorePower_W);
        float sharedCachesPower = SharedCaches.Sum(c => (c != null && c.Technology != null) ? c.GetPower() : 0);
        TotalPowerDraw_W = allCoresPower + sharedCachesPower + CcdInterconnect.Power_W;

        // --- CÁLCULO DE DESEMPENHO MULTI-CORE (O PONTO CRÍTICO) ---
        float totalRawPerformance = Cores.Sum(core => core.SingleCorePerformance);

        // **O GARGALO E O TRADE-OFF**
        // Calculamos a eficiência multi-core baseada no interconector.
        int coreCount = Cores.Count;
        // A eficiência base é 100%. Perdemos um pouco para cada núcleo devido à contenção.
        float multiCoreEfficiency = 1.0f - (coreCount * CcdInterconnect.ContentionFactor);

        // Se o número de núcleos exceder o suportado, aplicamos uma penalidade severa.
        if (coreCount > CcdInterconnect.MaxSupportedConnections)
        {
            int coresEmExcesso = coreCount - CcdInterconnect.MaxSupportedConnections;
            float penaltyFactor = 1 - (Mathf.Pow(1.8f, coresEmExcesso) - 1.0f) / 100;
            multiCoreEfficiency *= penaltyFactor;
        }

        multiCoreEfficiency = Mathf.Max(0.01f, multiCoreEfficiency);

        MultiCorePerformance = totalRawPerformance * multiCoreEfficiency;
        SingleCorePerformance = Cores.Distinct().Max(core => core.SingleCorePerformance);
    }
}