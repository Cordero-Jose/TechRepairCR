$(function () {
    'use strict';

    var apiUrl = '/api/ordenes';
    var ordenes = [];

    var estados = {
        Pendiente: { texto: 'Pendiente', badge: 'bg-secondary' },
        EnReparacion: { texto: 'En reparación', badge: 'bg-warning text-dark' },
        Reparado: { texto: 'Reparado', badge: 'bg-info text-dark' },
        Entregado: { texto: 'Entregado', badge: 'bg-success' }
    };

    var formatoMoneda = new Intl.NumberFormat('es-CR', { style: 'currency', currency: 'CRC' });

    function mostrarAlerta(tipo, mensaje) {
        var $alerta = $('<div class="alert alert-dismissible fade show" role="alert"></div>')
            .addClass('alert-' + tipo)
            .text(mensaje)
            .append('<button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Cerrar"></button>');
        $('#ordenes-alertas').empty().append($alerta);
    }

    function mensajeDeError(xhr) {
        switch (xhr.status) {
            case 401: return 'Su sesión expiró. Inicie sesión nuevamente.';
            case 403: return 'No tiene permisos para realizar esta acción.';
            case 404: return 'La orden no existe o ya fue eliminada.';
            case 409: return (xhr.responseJSON && xhr.responseJSON.detail) || 'La operación no se puede realizar en el estado actual de la orden.';
            case 400: return (xhr.responseJSON && xhr.responseJSON.detail) || 'Los datos enviados no son válidos.';
            default: return 'Ocurrió un error inesperado. Intente nuevamente más tarde.';
        }
    }

    function actualizarContadores() {
        $.each(estados, function (clave) {
            var total = ordenes.filter(function (o) { return o.estado === clave; }).length;
            $('#contador-' + clave).text(total);
        });
    }

    function renderTabla() {
        var filtro = $('#filtro-estado').val();
        var visibles = filtro ? ordenes.filter(function (o) { return o.estado === filtro; }) : ordenes;
        var $tbody = $('#ordenes-tbody').empty();

        if (visibles.length === 0) {
            $tbody.append('<tr><td colspan="5" class="text-center text-muted">No hay órdenes para mostrar.</td></tr>');
            return;
        }

        $.each(visibles, function (_, orden) {
            var info = estados[orden.estado] || { texto: orden.estado, badge: 'bg-secondary' };
            var $fila = $('<tr></tr>');

            $fila.append($('<td></td>').text(orden.equipo));
            $fila.append($('<td></td>').text(orden.clienteNombre || ''));
            $fila.append($('<td></td>').text(formatoMoneda.format(orden.costoEstimado)));
            $fila.append($('<td></td>').append($('<span class="badge"></span>').addClass(info.badge).text(info.texto)));

            var $accion = $('<td class="text-end"></td>');
            if (orden.estado !== 'Entregado') {
                $accion.append(
                    $('<button type="button" class="btn btn-sm btn-outline-primary btn-avanzar">Avanzar estado</button>')
                        .attr('data-id', orden.id)
                );
            }
            $fila.append($accion);
            $tbody.append($fila);
        });
    }

    function cargarOrdenes() {
        return $.ajax({ url: apiUrl, method: 'GET', dataType: 'json' })
            .done(function (data) {
                ordenes = data;
                actualizarContadores();
                renderTabla();
            })
            .fail(function (xhr) {
                $('#ordenes-tbody').html('<tr><td colspan="5" class="text-center text-muted">No se pudieron cargar las órdenes.</td></tr>');
                mostrarAlerta('danger', mensajeDeError(xhr));
            });
    }

    $('#filtro-estado').on('change', renderTabla);

    $('#ordenes-tbody').on('click', '.btn-avanzar', function () {
        var $boton = $(this).prop('disabled', true);
        var id = $boton.data('id');

        $.ajax({ url: apiUrl + '/' + encodeURIComponent(id) + '/estado', method: 'PUT', dataType: 'json' })
            .done(function () {
                mostrarAlerta('success', 'El estado de la orden se actualizó correctamente.');
                cargarOrdenes();
            })
            .fail(function (xhr) {
                $boton.prop('disabled', false);
                mostrarAlerta('danger', mensajeDeError(xhr));
                cargarOrdenes();
            });
    });

    cargarOrdenes();
});
