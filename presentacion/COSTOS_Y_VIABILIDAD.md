# Costos y viabilidad de BARBER & BEAUTY

Hito 5 · Equipo Virus · Código de referencia `b235bfe` · 12 de diciembre de 2026.

## Público y propuesta de valor

Barberías y salones pequeños que gestionan citas en papel, hojas de cálculo o conversaciones dispersas y disponen de un equipo Windows. La recepción puede centralizar clientes, servicios, horarios y ausencias, consultar la agenda y prevenir reservas superpuestas. La edición SQL Server permite operar la agenda en el equipo local. WhatsApp abre un borrador para revisión del operador y el asesor de estilo requiere una configuración opcional.

## Costos en bolivianos

**Gasto real documentado.** No se dispone de comprobantes ni de un registro consolidado de horas del proyecto. El costo histórico de desarrollo, equipos e instalación queda sin determinar. **Costo publicado del motor.** SQL Server Express tiene licencia de Bs 0. La licencia de Windows, el equipo y su operación se presupuestan según el local. [Licenciamiento oficial de Microsoft](https://www.microsoft.com/licensing/guidance/SQL).

| Concepto | Estimación o método de cálculo en Bs |
|---|---|
| Desarrollo académico | Horas efectivas de análisis, programación, QA y documentación × costo hora. Las horas y el costo hora están pendientes de confirmación. |
| Instalación y capacitación | Supuesto de planificación para una sede y un equipo, 2–4 horas × tarifa local cotizada en Bs/h. Incluye instalación, conexión, prueba y explicación al operador. |
| Infraestructura | Bs 0 de inversión incremental inicial si ya existen equipo Windows, licencia y espacio para respaldos. Si falta alguno, incluir cotización en Bs, electricidad y medio de respaldo según la operación real. |
| Mantenimiento | Supuesto de 1–2 h/mes × tarifa en Bs/h para respaldos, comprobaciones y soporte básico. Cotizar aparte las incidencias, las visitas y la recuperación urgente. |
| Asesor con IA | Bs 0 de consumo de API mientras esté deshabilitado. Si se activa, presupuestar el uso medido, el tipo de cambio efectivo y los cargos del medio de pago. |

**Ejemplo de sensibilidad del asesor.** La referencia publicada para el modelo predeterminado `gpt-4.1-mini` marca USD 0,40 por millón de tokens de entrada y USD 1,60 por millón de salida, y muestra el modelo como obsoleto. Con **100 consultas hipotéticas** de **2.000 tokens de entrada** y **500 de salida** cada una, la referencia sería **Bs (0,16 × tipo de cambio efectivo en Bs/USD)** antes de recargos. Las fotos pueden cambiar el conteo y el modelo puede variar, por lo que debe confirmarse la disponibilidad y tarifa antes de ofrecer el servicio. El ejemplo no representa una medición ni un consumo facturado. [Tarifas del modelo](https://developers.openai.com/api/docs/models/gpt-4.1-mini) · [Estimador oficial de imágenes](https://developers.openai.com/api/docs/guides/image-cost-calculator).

## Comercialización y viabilidad

- **Instalación por sede y soporte por evento.** Adecuado para un piloto con un equipo existente. El precio debe cubrir instalación, capacitación y tiempo de soporte.
- **Cuota de mantenimiento.** Puede incluir respaldo supervisado y soporte con horarios y alcance acordados. La cuota puede fijarse tras medir el trabajo mensual en el piloto.
- **Piloto con evaluación posterior.** Medir tiempo de registro, colisiones evitadas, adopción del personal y recuperación tras fallas. Comparar el ahorro mensual con el costo operativo antes de fijar precio.

El escenario más viable para evaluar es una sede que ya cuenta con Windows, necesita agenda operada por recepción y acepta encargarse de los respaldos o contratar el servicio. Una hoja de cálculo exige menos infraestructura, pero deja al operador la verificación de solapamientos y horarios. Plataformas como Fresha ofrecen reservas públicas, recordatorios y pagos, funciones ajenas al alcance de esta compilación. Conviene cotizar por separado disponibilidad local, cargos y condiciones de cualquier servicio externo. [Funciones y estructura comercial de Fresha](https://www.fresha.com/en-GB/pricing).

La aceptación en otro equipo y la disposición a pagar siguen pendientes. No hay datos de ventas ni de ahorro observado en un salón.
