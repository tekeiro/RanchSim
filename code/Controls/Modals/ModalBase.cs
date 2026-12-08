using Godot;
using System;

/// <summary>
/// Base para todos los modales (modal_simple.tscn y modal_book.tscn).
/// Gestiona título, botones OK/Cancelar, Esc para cancelar y abrir/cerrar.
///
/// En las clases hijas NO sobrescribas _Ready/_ExitTree: usa OnReady/OnExit.
/// Para personalizar el comportamiento sobrescribe CanAccept, OnAccept, OnCancel,
/// OnOpened y OnClosed.
/// </summary>
public partial class ModalBase : Control
{
	[Export]
	public string Title { get; set; } = "";

	/// Si es false, el modal no se cierra solo al pulsar OK (útil para validar o
	/// para modales que siguen abiertos tras una acción).
	[Export]
	public bool CloseOnAccept { get; set; } = true;

	/// Esc (ui_cancel) cancela el modal.
	[Export]
	public bool CancelOnEscape { get; set; } = true;

	protected Label lbTitle;
	protected TextureButton btnOk;
	protected TextureButton btnCancel;

	public event Action Accepted;
	public event Action Cancelled;

	public bool IsOpen => Visible;

	public sealed override void _Ready()
	{
		lbTitle = GetNodeOrNull<Label>("%lbTitle");
		btnOk = GetNodeOrNull<TextureButton>("%btnOk");
		btnCancel = GetNodeOrNull<TextureButton>("%btnCancel");

		if (lbTitle != null && !string.IsNullOrEmpty(Title))
			lbTitle.Text = Title;

		if (btnOk != null) btnOk.Pressed += OnBtnOkPressed;
		if (btnCancel != null) btnCancel.Pressed += OnBtnCancelPressed;

		OnReady();
	}

	public sealed override void _ExitTree()
	{
		if (btnOk != null) btnOk.Pressed -= OnBtnOkPressed;
		if (btnCancel != null) btnCancel.Pressed -= OnBtnCancelPressed;

		OnExit();
	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (!Visible || !CancelOnEscape) return;

		if (@event.IsActionPressed("ui_cancel"))
		{
			GetViewport().SetInputAsHandled();
			Cancel();
		}
	}

	// ---------- API pública ----------

	public void Open()
	{
		Visible = true;
		OnOpened();
	}

	public void Close()
	{
		Hide();
		OnClosed();
	}

	public void Accept()
	{
		if (!CanAccept()) return;

		OnAccept();
		Accepted?.Invoke();
		if (CloseOnAccept) Close();
	}

	public void Cancel()
	{
		OnCancel();
		Cancelled?.Invoke();
		Close();
	}

	public void SetTitle(string title)
	{
		Title = title;
		if (lbTitle != null) lbTitle.Text = title;
	}

	/// Activa/desactiva el botón OK (p. ej. hasta que haya algo seleccionado).
	protected void SetOkEnabled(bool enabled)
	{
		if (btnOk != null) btnOk.Disabled = !enabled;
	}

	// ---------- Hooks para las clases hijas ----------

	/// Equivalente a _Ready: obtén aquí los nodos propios del modal.
	protected virtual void OnReady() { }

	/// Equivalente a _ExitTree: desuscribe aquí tus eventos.
	protected virtual void OnExit() { }

	/// Se llama justo después de mostrarse.
	protected virtual void OnOpened() { }

	/// Se llama justo después de ocultarse (al aceptar, cancelar o Close()).
	protected virtual void OnClosed() { }

	/// Devuelve false para impedir aceptar.
	protected virtual bool CanAccept() => true;

	/// Se llama al pulsar OK, antes de lanzar Accepted y cerrar.
	protected virtual void OnAccept() { }

	/// Se llama al cancelar, antes de lanzar Cancelled y cerrar.
	protected virtual void OnCancel() { }

	// ---------- Internos ----------

	private void OnBtnOkPressed() => Accept();
	private void OnBtnCancelPressed() => Cancel();
}
