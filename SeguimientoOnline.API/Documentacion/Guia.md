Este API guarda dos cosas de **Seguimiento Online**: el registro de los reportes que se consultan y las actas firmadas de entrega de equipos.

Solo recibe datos: no tiene consultas.

## Cómo leer esta página

- Cada endpoint explica qué hace, qué recibe y qué devuelve.
- El botón **Probar** envía una llamada **real a este servidor**: lo que envíe queda guardado.

## Primera llamada

Registrar la consulta de un reporte:

```bash
curl -X POST "https://SERVIDOR/api/v1/Reports/Insert" \
  -H "Content-Type: application/json" \
  -d '{ "nameReport": "Visitas", "controllerName": "Visitas", "actionName": "Index", "bodyParams": "cmpy=RE" }'
```

```javascript
const respuesta = await fetch("https://SERVIDOR/api/v1/Reports/Insert", {
  method: "POST",
  headers: { "Content-Type": "application/json" },
  body: JSON.stringify({
    nameReport: "Visitas",
    controllerName: "Visitas",
    actionName: "Index",
    bodyParams: "cmpy=RE",
  }),
});
const guardados = await respuesta.json(); // 1 si lo guardó
```

## Formatos

- **Cuerpo:** siempre JSON.
- **Fechas:** `2026-12-29T10:30:00`.
- **Archivos:** en Base64, dentro del JSON y sin el prefijo `data:`.

## Cómo interpretar la respuesta

| Código | Qué pasó | Qué hacer |
| --- | --- | --- |
| `200` | Se guardó. | Nada más. |
| `400` | Falta un dato o no es válido. | Corrija la solicitud. Repetirla igual no sirve. |
| `500` | Error interno. | Repórtelo con la hora de la llamada. En las actas, revise antes de repetir: pudo quedar guardada. |

## Guardar un acta de entrega

1. Genere el PDF con la firma.
2. Conviértalo a Base64 y quítele el prefijo `data:application/pdf;base64,`.
3. Envíelo a `Reports/InsertEncuesta` con los datos del equipo.

```javascript
const base64 = pdfComoDataUrl.split(",")[1];
```
