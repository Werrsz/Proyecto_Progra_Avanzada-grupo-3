// Tema claro/oscuro: solo se guarda la preferencia visual (nunca datos de sesión).
(function () {
  const raiz = document.documentElement;

  function aplicarTema(tema) {
    raiz.setAttribute('data-bs-theme', tema);
    localStorage.setItem('tema', tema);
  }

  document.addEventListener('click', function (e) {
    const boton = e.target.closest('[data-cambiar-tema]');
    if (!boton) return;
    aplicarTema(raiz.getAttribute('data-bs-theme') === 'dark' ? 'light' : 'dark');
  });

  // Avisos (toasts): se cierran solos a los 5 s o con el botón.
  function cerrarAviso(aviso) {
    if (!aviso || aviso.classList.contains('saliendo')) return;
    aviso.classList.add('saliendo');
    setTimeout(() => aviso.remove(), 200);
  }

  document.addEventListener('click', function (e) {
    const cerrar = e.target.closest('[data-cerrar-aviso]');
    if (cerrar) cerrarAviso(cerrar.closest('.aviso'));
  });

  document.querySelectorAll('.aviso').forEach(function (aviso) {
    setTimeout(() => cerrarAviso(aviso), 5000);
  });
})();
