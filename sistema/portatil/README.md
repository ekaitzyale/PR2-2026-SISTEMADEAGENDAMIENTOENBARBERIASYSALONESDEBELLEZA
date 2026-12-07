# BARBER & BEAUTY RC1 · alternativa portátil JSON

Extrae `BARBER_BEAUTY_RC1_WINDOWS.zip` y abre `BarberBeauty.exe` en Windows con .NET Framework 4.8. Esta edición funciona sin SQL Server, SSMS ni Visual Studio. Está destinada a facilitar las pruebas, sujeta a aceptación del docente para la evaluación.

1. Registra un cliente, un profesional y un servicio ficticios.
2. Programa una cita futura y prueba que otra cita superpuesta del mismo profesional se rechaza.
3. Cierra el programa, vuelve a abrirlo y comprueba los registros.

Los datos quedan en `%LOCALAPPDATA%\BarberBeautyRC2\datos.json`. El nombre histórico de la carpeta conserva compatibilidad con los datos de instalaciones anteriores. Ejecuta una sola instancia a la vez y conserva una copia del archivo si necesitas respaldarlo. La edición principal usa SQL Server y ambos almacenamientos son independientes.

[Estado y descargas RC1](https://github.com/ekaitzyale/PR2-2026-SISTEMADEAGENDAMIENTOENBARBERIASYSALONESDEBELLEZA/releases/tag/v1.0.0-rc.1)
