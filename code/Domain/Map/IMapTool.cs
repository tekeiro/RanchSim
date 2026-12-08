
using Godot;

public interface IMapTool
{
    /// <summary>
    /// Indica si la herramienta puede colocar varios a la vez
    /// </summary>
    bool AllowBatchTooling { get; }

    /// <summary>Se activa la herramienta. Crear fantasmas, cursores, etc.</summary>
    void OnEnter(MapInteraction ctx);

    /// <summary>Se desactiva (por terminar, cancelar o cambiar a otra). Limpiar lo creado en OnEnter.</summary>
    void OnExit();

    /// <summary>El ratón está sobre una celda nueva.</summary>
    void OnHover(Vector2I cell);

    /// <summary>Clic izquierdo en una celda. Devuelve true si la herramienta ha terminado.</summary>
    bool OnClick(Vector2I cell);

    /// <summary>El jugador cancela (clic derecho / Esc).</summary>
    void OnCancel();
}