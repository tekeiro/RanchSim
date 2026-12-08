He metido en tu proyecto todos los archivos de la plantilla. No he tocado HireWorkersWindow ni 9patch_book.tres. No lo he probado en Godot, así que ábrelo y compila (Alt+B) antes de usarlo. Al abrirlo, Godot les añadirá los uid a los archivos nuevos.

Qué he añadido

assets/ui/windows/BookPage.png y assets/ui/styles/9patch_book_page.tres: la página suelta, con el borde de abajo repetido en vez de estirado.
assets/ui/ui_theme.tres: las variaciones BookPanel, PagePanel, ListPanel, ListScroll y TitleLabel, y los Label en marrón oscuro para que se lean sobre el papel. El tema va puesto en la raíz de cada modal, así que no afecta al resto de la interfaz.
code/Controls/Modals/ModalBase.cs: el script base de todos los modales.
assets/ui/controls/modals/base/modal_simple.tscn: una página, con %lbTitle, %Content y el pie de botones.
assets/ui/controls/modals/base/modal_book.tscn: dos páginas, con %LeftContent, %RightContent y el pie de botones en la página derecha.
script_templates/Control/Modal.cs: la plantilla de script.

Las dos escenas llevan un fondo oscuro semitransparente (Backdrop). Si no te gusta, lo ocultas. Los colores del tema son una primera propuesta, cámbialos a tu gusto.

Cómo crear un modal nuevo

Haz clic derecho en modal_simple.tscn o modal_book.tscn y elige "Nueva escena heredada".
En la raíz, quita el script y adjunta uno nuevo eligiendo la plantilla Modal. Ese script hereda de ModalBase.
Mete tus nodos dentro de %Content (o de %LeftContent y %RightContent) y pon el Title en el inspector.
Desde UiContainer, ábrelo con Open() o con tu propio método que rellene el contenido y luego llame a Open(), y escucha Accepted y Cancelled.

Cómo funciona ModalBase

_Ready y _ExitTree están sellados para que no se te olvide llamar a base. En tus scripts usa OnReady y OnExit.
Para cambiar el comportamiento sobrescribes CanAccept, OnAccept, OnCancel, OnOpened y OnClosed.
SetOkEnabled(bool) activa o desactiva el botón OK, por ejemplo hasta que haya algo seleccionado.
La tecla Esc cancela el modal.
Con CloseOnAccept = false el modal sigue abierto después de pulsar OK.

