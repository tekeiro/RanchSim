
public readonly record struct FarmPlotEvent(
    FarmPlotEventType Type,
    FarmPlot Plot,
    ThreatType? Threat
);