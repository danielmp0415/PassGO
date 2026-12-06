// PassGO Core · comportamiento común del panel
(function () {
    'use strict';

    // Menú lateral en pantallas pequeñas.
    var boton = document.querySelector('.abrir-menu');
    if (boton) {
        boton.addEventListener('click', function (e) {
            e.stopPropagation();
            var abierto = document.body.classList.toggle('menu-abierto');
            boton.setAttribute('aria-expanded', abierto ? 'true' : 'false');
        });
        document.addEventListener('click', function (e) {
            if (document.body.classList.contains('menu-abierto') && !e.target.closest('.lateral')) {
                document.body.classList.remove('menu-abierto');
                boton.setAttribute('aria-expanded', 'false');
            }
        });
    }

    // Buscador que filtra las filas de una tabla: <input data-filtrar="#idTabla">
    document.querySelectorAll('input[data-filtrar]').forEach(function (campo) {
        var tabla = document.querySelector(campo.getAttribute('data-filtrar'));
        if (!tabla) return;
        campo.addEventListener('input', function () {
            var texto = campo.value.trim().toLowerCase();
            tabla.querySelectorAll('tbody tr').forEach(function (fila) {
                fila.hidden = texto !== '' && fila.textContent.toLowerCase().indexOf(texto) === -1;
            });
        });
    });

    // "Mostrar contraseña": <input type="checkbox" data-mostrar="idCampo">
    document.querySelectorAll('input[data-mostrar]').forEach(function (casilla) {
        var campo = document.getElementById(casilla.getAttribute('data-mostrar'));
        if (!campo) return;
        casilla.addEventListener('change', function () {
            campo.type = casilla.checked ? 'text' : 'password';
        });
    });
})();

// Gráfico de una sola serie con el estilo del panel (Chart.js).
// tipo: 'bar' | 'line'; formato: función opcional para mostrar los valores.
window.graficoPassGO = function (idCanvas, tipo, etiquetas, valores, nombreSerie, formato) {
    if (typeof Chart === 'undefined') return;
    var azul = '#0075d6';
    var texto = '#5a6878';
    var rejilla = '#edf1f5';
    formato = formato || function (v) { return v.toLocaleString('es-DO'); };

    Chart.defaults.font.family = '"Segoe UI", system-ui, sans-serif';
    Chart.defaults.color = texto;

    new Chart(document.getElementById(idCanvas), {
        type: tipo,
        data: {
            labels: etiquetas,
            datasets: [{
                label: nombreSerie,
                data: valores,
                backgroundColor: tipo === 'bar' ? azul : 'rgba(0,117,214,.08)',
                borderColor: azul,
                borderWidth: tipo === 'bar' ? 0 : 2,
                borderRadius: 4,
                borderSkipped: 'bottom',
                maxBarThickness: 56,
                fill: tipo === 'line',
                tension: 0.25,
                pointRadius: 4,
                pointHoverRadius: 6,
                pointBackgroundColor: azul,
                pointBorderColor: '#fff',
                pointBorderWidth: 2
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            interaction: { mode: 'index', intersect: false },
            plugins: {
                legend: { display: false },   // una sola serie: el título la nombra
                tooltip: {
                    backgroundColor: '#102a4c',
                    padding: 10,
                    displayColors: false,
                    callbacks: { label: function (c) { return nombreSerie + ': ' + formato(c.parsed.y); } }
                }
            },
            scales: {
                x: { grid: { display: false }, border: { color: '#dfe6ee' } },
                y: {
                    beginAtZero: true,
                    grid: { color: rejilla },
                    border: { display: false },
                    ticks: { precision: 0, callback: function (v) { return formato(v); } }
                }
            }
        }
    });
};
