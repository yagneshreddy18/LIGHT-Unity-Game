using System;

public static class LIGHTUIEvents
{
    public static Action<float, float> OnHealthChanged;
    public static Action<int> OnKeyCountChanged;
    public static Action<string> OnObjectiveChanged;
    public static Action<bool> OnPowerChanged;
    public static Action<string, bool> OnInteractionPrompt;
    public static Action<bool> OnPauseChanged;
    public static Action OnGameOver;
    public static Action OnMissionComplete;
}
