// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

var Lista_Ingredientes = () => {
    $.get(`/Ingredientes/ListaIngredientes`, async (listaIngredientes) => {
        console.log(listaIngredientes, 'Lista de Ingredientes');
        html = "";
        $.each(listaIngredientes, (index, ingrediente) => {
            html += `<tr data-id="${ingrediente.id}" data-nombre="${ingrediente.nombre}" data-unidad="${ingrediente.unidad}" >
                    <td> ${ingrediente.nombre} </td>                    
                    <td> <input id="qty_${ingrediente.id}" type="number" min="1" value="0" /> </td>
                    <td> ${ingrediente.unidad} </td>
                    <td> <button type="button" onclick="cargaringrediente(this)" class="btn-success"
                    data-id="${ingrediente.id}" data-nombre="${ingrediente.nombre}" data-unidad="${ingrediente.unidad}"
                    >+</button></td>
                </tr>
            `;
        })
        await $("#Lista_ingredientes").html(html)
    })
}


var cargaringrediente = (ingrediente) => {
    const id = ingrediente.dataset.id;
    const nombre = ingrediente.dataset.nombre;    
    const cantidad = parseInt(document.getElementById(`qty_${id}`).value)
    const unidad = ingrediente.dataset.unidad;

    if (cantidad <= 0 || isNaN(cantidad)) {
        alert('Ingrese una cantidad del ingrediente valida');
        return;
    }

    const $tbody = $('#ingredientesTable tbody');
    let fila = $tbody.find(`tr[data-id="${id}"]`);
    console.log(fila, 'valor de fila');
    if (fila.length) {
        const cantidadActual = parseInt(fila.find('input[name="Cantidad[]"]').val()) || 0;
        const nuevoCantidad = cantidadActual + cantidad;
        fila.find('input[name="Cantidad[]"]').val(nuevoCantidad);                
    } else {
        const fila = `<tr data-id="${id}" data-nombre="${nombre}" data-unidad="${unidad}">
                        <td data-nombre="nombre">${nombre}</td>
                        <td><input type="number" name="Cantidad[]" min="1" value=${cantidad}></td>
                        <td data-unidad="unidad">${unidad}</td>
                        <td><button type="button" class="btn-remove btn btn-danger" onclick="eliminarFila(this)">X</button></td>
                    </tr>`;
        $('#ingredientesTable tbody').append(fila);
    }
}

$(document).on("click", ".btn-remove", function () {
    $(this).closest('tr').remove();
});


 var crear_receta = async () => {
     //Nombre,Descripcion,TiempoPreparacion,Dificultad,Id,isDelete
     //Obteniendo nuestro objeto cliente
     //validando los campos
     if ($('#Nombre').val() === '') {
         alert('Ingrese un nombre para la receta');
         return;
     }
     if ($('#Descripcion').val() === '') {
         alert('Ingrese una descripcion para la receta');
         return;
     }
     if ($('#TiempoPreparacion').val() === '') {
         alert('Ingrese un tiempo de preparacion para la receta');
         return;
     }
     if ($('#Dificultad').val() === '') {
         alert('Ingrese una dificultad para la receta');
         return;
     }
                
     const items = [];
     let subTotal = 0;
     const $tbody = $('#ingredientesTable tbody tr[data-id]');
     console.log($tbody, 'tbody');
     $.each($tbody, function () {
         const $tr = $(this);
         const id = $tr.data('id');
         const nombre = $tr.data('nombre');       
         const cantidad = parseInt($tr.find('input[name="Cantidad[]"]').val());
         const unidad = $tr.data('unidad');
         console.log(id, nombre, cantidad, unidad, 'valores de ingrediente');
         if (id && nombre && !isNaN(cantidad) && unidad) {
             items.push({ IngredientesModelId: id, Nombre: nombre, Cantidad: cantidad, Unidad: unidad });
         }
     });
     console.log(items, 'items de ingredientes');
     if (items.length === 0) {
         alert('Ingrese al menos un ingrediente');
         return;
     }

     let recetasModel = {
             Id: 0,
             Nombre: $('#Nombre').val(),
             Descripcion: $('#Descripcion').val(),
             TiempoPreparacion: parseInt($('#TiempoPreparacion').val()),
             Dificultad: $('#Dificultad').val(),
             isDelete: $('#isDelete').is(':checked'),
             Ingredientes: items
     };
     let JSONreceta = JSON.stringify(recetasModel);

     console.log(recetasModel, JSONreceta, 'Receta a enviar');

     $.ajax({
         url: `/api/RecetasApi`,
         type: 'POST',
         data: JSONreceta,
         headers: {
             'Content-Type': 'application/json'
         },         
         success: function (result) {
             if (result.success) {
                 console.log(result, 'Receta creada exitosamente');
                 alert('Receta creada exitosamente');
                 window.location.href = '/Recetas/Index';
             } else {
                 alert('Error al crear la receta: ' + result.message);
             }
         },
         error: function (xhr, status, error) {
             console.error('Error al agregar el cliente:', error);
         }
     });

}