using System;
using UnityEngine;

[Serializable]
public class FrontEndProfile
{
    [Header("Estrutura Principal")]
    [Tooltip("O número de instruções que podem ser decodificadas por ciclo. Impacto direto no IPC.")]
    [Range(1, 12)] public int DecodeWidth = 4;
    
    [Header("Qualidade do Design")]
    [Tooltip("Um multiplicador que representa a qualidade geral de todos os componentes de apoio (Preditor de Desvio, Cache de µOp, etc.). 1.0 é a base.")]
    [Range(0.6f, 2.0f)] public float TechEfficiency = 1.0f;

    [Header("Custos Físicos")]
    [Range(0.1f, 4.0f)] public float BaseArea = 0.5f; // mm² por via de decodificador
    [Range(0.1f, 4.0f)] public float BasePower = 0.8f; // Watts por via de decodificador @ 3GHz
}

[Serializable]
public class ExecutionEngineProfile
{
    [Header("Estrutura Principal")]
    [Tooltip("Unidades de Cálculo de Inteiros.")]
    [Range(1, 12)] public int IntegerUnits = 4;
    [Tooltip("Unidades de Cálculo de Ponto Flutuante (e vetorial).")]
    [Range(1, 12)] public int FloatingPointUnits = 2;

    [Header("Qualidade do Design")]
    [Tooltip("Um multiplicador que representa a qualidade do agendador, ROB e outros componentes de apoio. 1.0 é a base.")]
    [Range(0.8f, 2.0f)] public float TechEfficiency = 1.0f;

    [Header("Custos Físicos")]
    [Range(0.1f, 4.0f)] public float BaseArea = 0.8f; // mm² por unidade de execução
    [Range(0.1f, 4.0f)] public float BasePower = 1.5f; // Watts por unidade de execução @ 3GHz
}