// meta-name: Modal
// meta-description: Modal que hereda de ModalBase (título, OK/Cancelar, Esc para cancelar)
// meta-default: false
using _BINDINGS_NAMESPACE_;
using System;

public partial class _CLASS_ : ModalBase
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
	public void Show_CLASS_()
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
