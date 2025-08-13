using UnityEngine;
using System.Linq;
using System.Collections.Generic;

[System.Serializable]
public class ProcessorDesign
{
    // --- COMPONENTES DO DESIGN FINAL ---
    public string ProductName;
    public List<ProcessorComplexDesign> CCDs;
    
    // Renomeado para clareza: este interconector liga os CCDs.
    public Interconnect DieToDieInterconnect; 
    [Header("Métricas de Largura de Banda")]
    public float TotalBandwidthDemand_GBs;
    public float EffectiveBandwidth_GBs;
    public float BandwidthThrottleFactor;
    // Métricas FINAIS do processador completo
    [Header("Métricas de Performance")]
    public float SingleCorePerformance; // O melhor single-core de TODO o processador
    public float MultiCorePerformance;
    [Header("Métricas de Consumo e Área")]
    public float TotalPowerDraw_W;
    public float TotalDieArea_mm2;
    
    public ProcessorDesign(string name, List<ProcessorComplexDesign> complexList, Interconnect dieInterconnect)
    {
        ProductName = name;
        CCDs = complexList;
        DieToDieInterconnect = dieInterconnect;
        CalculateFinalMetrics();
    }

    public void CalculateFinalMetrics()
    {
        if (CCDs == null || CCDs.Count == 0 || DieToDieInterconnect == null) return;

        foreach (var ccd in CCDs)
        {
            // Garantimos que as métricas de cada CCD já foram calculadas
            if(ccd.MultiCorePerformance == 0) // Simples verificação
                ccd.CalculateCCDMetrics();
        }

        // IMPLEMENTADO: O melhor Single-Core do CPU é o maior valor entre os melhores de cada CCD.
        SingleCorePerformance = CCDs.Max(ccd => ccd.SingleCorePerformance);

        // --- CÁLCULO DE ÁREA E POTÊNCIA TOTAIS ---
        TotalDieArea_mm2 = CCDs.Sum(ccd => ccd.TotalDieArea_mm2) + DieToDieInterconnect.Area_mm2;
        TotalPowerDraw_W = CCDs.Sum(ccd => ccd.TotalPowerDraw_W) + DieToDieInterconnect.Power_W;


        TotalBandwidthDemand_GBs = CCDs.Sum(ccd => ccd.ExternalBandwidthDemand_GBs);
        // A eficiência diminui ligeiramente com cada CCD adicional (simulando perda de sinal/complexidade).
        float scalingEfficiencyLoss = (CCDs.Count - 1) * 0.02f; // Perda de 2% por CCD extra.
        float finalEfficiency = DieToDieInterconnect.BandwidthEfficiency - scalingEfficiencyLoss;
        EffectiveBandwidth_GBs = DieToDieInterconnect.Bandwidth_GBs * Mathf.Max(0.1f, finalEfficiency);

        if (TotalBandwidthDemand_GBs <= EffectiveBandwidth_GBs)
        {
            
            BandwidthThrottleFactor = 1.0f;
        }
        else
        {
            BandwidthThrottleFactor = EffectiveBandwidth_GBs / TotalBandwidthDemand_GBs;
        }

        // --- CÁLCULO DE DESEMPENHO MULTI-CORE FINAL ---
        float totalRawPerformance = CCDs.Sum(ccd => ccd.MultiCorePerformance);

        int ccdCount = CCDs.Count;
        float multiCcdEfficiency = 1.0f - (ccdCount * DieToDieInterconnect.ContentionFactor);

        // IMPLEMENTADO: Penalidade exponencial por usar mais CCDs do que o interconector principal suporta.
        if (ccdCount > DieToDieInterconnect.MaxSupportedConnections)
        {
            int ccdsEmExcesso = ccdCount - DieToDieInterconnect.MaxSupportedConnections;
            float penaltyFactor = Mathf.Pow(2.0f, ccdsEmExcesso) - 1.0f; // Penalidade ainda mais severa aqui!
            multiCcdEfficiency -= penaltyFactor;
        }

        multiCcdEfficiency = Mathf.Max(0.1f, multiCcdEfficiency);
        MultiCorePerformance = totalRawPerformance * multiCcdEfficiency * BandwidthThrottleFactor;
    }
}