using Godot;
using System;

public partial class BuySeedsModal : ModalBase
{
	// Evento con el resultado del modal (cámbialo o bórralo según lo que devuelva)
	// public event Action<TuTipo> Confirmed;

	protected override void OnReady()
	{
		// Obtén aquí tus nodos con GetNode<...>("%nombre")
	}

	protected override void OnExit()
	{
		// Desuscribe aquí tus eventos
	}

	/// Abre el modal con los datos que necesite
	public void ShowBuySeedsModal()
	{
		// Rellenar contenido...
		Open();
	}

	protected override bool CanAccept()
	{
		return true;
	}

	protected override void OnAccept()
	{
		// Confirmed?.Invoke(...);
	}

	protected override void OnCancel()
	{
	}
}
