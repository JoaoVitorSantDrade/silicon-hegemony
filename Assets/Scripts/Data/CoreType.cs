using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "NewCoreType", menuName = "Processor/Core Type")]
public class CoreType : ScriptableObject
{
    [Header("Identificação do Núcleo")]
    public string CoreTypeName = "Performance-Core";
    public float ClockSpeed_GHz = 4.5f;

    [Header("Microarquitetura do Núcleo")]
    public int TechnologyNode_nm = 10;
    public FrontEndProfile FrontEnd;
    public ExecutionEngineProfile ExecutionEngine;

    [Header("Hierarquia de Cache do Núcleo")]
    public List<CacheLevel> Caches;

    [HideInInspector] public float IPC;
    [HideInInspector] public float SingleCorePerformance;
    [HideInInspector] public float CoreArea_mm2;
    [HideInInspector] public float CorePower_W;
    [HideInInspector] public float BandwidthRequirement_GBs;

    // Este método é chamado para "validar" o design do núcleo.
    public void CalculateCoreMetrics()
    {
        //Cálculo de IPC (usando as mesmas fórmulas de antes)
        float maxFrontEndIPC = FrontEnd.DecodeWidth * FrontEnd.TechEfficiency;
        float maxBackEndIPC = (ExecutionEngine.IntegerUnits + ExecutionEngine.FloatingPointUnits) * ExecutionEngine.TechEfficiency;

        // Fator de memória agora itera pela lista de caches de dados (assumindo I-Cache é Caches[0])
        float memoryFactor = 0f;
        float remainingMissRate = 1.0f;
        for (int i = 0; i < Caches.Count; i++) 
        {
            var cache = Caches[i];
            if(cache == null || cache.Technology == null) continue;

            float hitContribution = remainingMissRate * cache.HitRate;
            memoryFactor += hitContribution * (1 - cache.AccessPenalty);
            remainingMissRate *= (1 - cache.HitRate);
        }

        IPC = Mathf.Min(maxFrontEndIPC, maxBackEndIPC) * memoryFactor;
        SingleCorePerformance = IPC * ClockSpeed_GHz;

        //CÁLCULO DINÂMICO DE BANDA
        //Demanda Bruta: Um núcleo mais "largo" e rápido demanda mais dados.
        float rawDataDemand = (FrontEnd.DecodeWidth * 2f) + ((ExecutionEngine.IntegerUnits + ExecutionEngine.FloatingPointUnits) * 1.5f);
        rawDataDemand *= ClockSpeed_GHz;

        // Alívio pelos Caches: Quanto os caches L1/L2 absorvem dessa demanda.
        float cacheAlleviationFactor = 0f;
        remainingMissRate = 1.0f;
        for (int i = 0; i < Caches.Count; i++)
        {
            var cache = Caches[i];
            if(cache == null || cache.Technology == null) continue;
            
            // L1 alivia 100%, L2 80%, L3 privado 60%, etc. (simplificação)
            float alleviationPower = 1.0f - (i * 0.2f); 
            cacheAlleviationFactor += remainingMissRate * cache.HitRate * Mathf.Max(0.01f, alleviationPower);
            remainingMissRate *= (1 - cache.HitRate);
        }

        // A demanda bruta menos o que o cache local conseguiu suprir.
        BandwidthRequirement_GBs = rawDataDemand * (1.0f - cacheAlleviationFactor);
        //CÁLCULO DE ÁREA
        //Usando os custos de área específicos para L1 e L2.
        float feArea = FrontEnd.BaseArea * FrontEnd.DecodeWidth;
        float beArea = ExecutionEngine.BaseArea * (ExecutionEngine.IntegerUnits + ExecutionEngine.FloatingPointUnits);
        float totalCacheArea = Caches.Sum(c => (c != null && c.Technology != null) ? c.GetArea() : 0);
        
        float techNodeFactor = 14f / TechnologyNode_nm;
        CoreArea_mm2 = (feArea + beArea + totalCacheArea) * (1 / techNodeFactor);


        //Cálculo de potência.
        float freqMultiplier = Mathf.Pow(ClockSpeed_GHz / 3.0f, 2);
        float fePower = FrontEnd.BasePower * freqMultiplier * FrontEnd.DecodeWidth;
        float bePower = ExecutionEngine.BasePower * freqMultiplier * (ExecutionEngine.IntegerUnits + ExecutionEngine.FloatingPointUnits);
        // Soma a potência de TODOS os caches na lista
        float totalCachePower = Caches.Sum(c => (c != null && c.Technology != null) ? c.GetPower() : 0);
        CorePower_W = fePower + bePower + totalCachePower;
    }
}