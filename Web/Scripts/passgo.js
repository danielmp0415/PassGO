// PassGO · comportamiento común del portal
(function () {
    'use strict';

    // ASP.NET acepta hasta 50 MB por envío (Web.config). Se avisa antes de subir más,
    // en vez de mostrar la página de error del servidor.
    var LIMITE_MB = 45;

    function listo(fn) {
        if (document.readyState !== 'loading') fn();
        else document.addEventListener('DOMContentLoaded', fn);
    }

    listo(function () {
        // "Mostrar contraseña"
        document.querySelectorAll('input[data-mostrar]').forEach(function (casilla) {
            var campo = document.getElementById(casilla.getAttribute('data-mostrar'));
            if (!campo) return;
            casilla.addEventListener('change', function () {
                campo.type = casilla.checked ? 'text' : 'password';
            });
        });

        // Muestra el nombre del archivo elegido debajo de cada campo de subida.
        document.querySelectorAll('input[type=file]').forEach(function (input) {
            var nota = document.createElement('span');
            nota.className = 'ayuda';
            input.insertAdjacentElement('afterend', nota);
            input.addEventListener('change', function () {
                var f = input.files[0];
                nota.textContent = f ? f.name + ' (' + (f.size / 1024 / 1024).toFixed(1) + ' MB)' : '';
            });
        });

        var form = document.forms[0];
        if (!form) return;

        form.addEventListener('submit', function (e) {
            var total = 0;
            form.querySelectorAll('input[type=file]').forEach(function (input) {
                for (var i = 0; i < input.files.length; i++) total += input.files[i].size;
            });
            if (total > LIMITE_MB * 1024 * 1024) {
                e.preventDefault();
                alert('Los archivos suman ' + (total / 1024 / 1024).toFixed(1) + ' MB. ' +
                      'El máximo por envío es ' + LIMITE_MB + ' MB. Use imágenes más livianas.');
                return;
            }

            // Evita envíos dobles mientras el servidor responde.
            var boton = document.activeElement;
            if (boton && boton.classList && boton.classList.contains('boton') && boton.type === 'submit') {
                setTimeout(function () {
                    boton.disabled = true;
                    boton.value = 'Enviando…';
                }, 0);
            }
        });
    });
})();
