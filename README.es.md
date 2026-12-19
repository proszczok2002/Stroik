# Stroik 1.32

- Stroik incluye una nueva calibración de fábrica del diapasón para las 88 notas de A0 a C8. El volumen y los armónicos se ajustan por nota. Las calibraciones personalizadas siguen teniendo prioridad.
- Si una nota fuerte o un par de notas supera el rango de la señal, Stroik reduce el nivel de toda la señal. Se mantiene el equilibrio entre las notas y sus armónicos sin recortar los picos.
- El paquete de Windows incluye el calibrador 1.0.4 con la misma calibración de fábrica y protección contra el recorte.

## Stroik 1.31

- Puedes afinar el piano en orden ascendente o desde el centro por quintas o con un intervalo propio de 1 a 87 semitonos. El recorrido por quintas pasa por todos los semitonos, primero hacia la izquierda y después hacia la derecha. Empieza en G4 para 85 teclas y en A4 para 88 teclas.
- La comprobación de consonancia puede desactivarse u ofrecer una quinta, una octava, una secuencia de tercera mayor, cuarta, quinta y octava, o notas propias separadas por comas. El recorrido desde el centro usa quintas de forma predeterminada.
- El control Volumen de voz ajusta los avisos de Stroik de 0 a 100 %. Al 0 %, los avisos se silencian y el modo híbrido omite la espera del sintetizador.
- El paquete de Windows incluye el calibrador 1.0.3.

## Stroik 1.30

- En la vista para principiantes, pulsa **Tab** para pasar a las indicaciones del método de afinación o del instrumento elegido. NVDA lee la línea donde está el cursor. Pulsa **flecha abajo** para leer la siguiente. **Insert+A** inicia la lectura continua con la distribución de teclado portátil de NVDA.
- Stroik conserva el texto seleccionado manualmente al regresar a las indicaciones. El paquete de Windows incluye el calibrador 1.0.3.

## Stroik 1.29

- En **Ajustes**, elige **Abrir el calibrador**. Stroik inicia `Stroik-Kalibrator.exe` desde su propia carpeta. Si el archivo no existe, Stroik ofrece descargarlo.
- Al iniciarse desde Stroik, el calibrador carga la calibración activa del diapasón o el ajuste de fábrica integrado para 71 notas. **Aplicar en Stroik** envía los cambios al afinador y cierra la ventana del calibrador. Si también quieres un archivo JSON separado, guárdalo antes con **Ctrl+S**. **Ctrl+O** abre un archivo de calibración.
- El calibrador 1.0.3 comparte el aspecto de Stroik. Puedes elegir **Como en Stroik**, **Claro** u **Oscuro**. El tema se guarda junto al programa, separado de los archivos de calibración.

## Stroik 1.28

- En la lista de notas, Ctrl+Arriba baja una octava y Ctrl+Abajo sube. I o S elige la siguiente nota sostenida, con Mayús elige la anterior.
- La vista clásica muestra el nombre breve de la nota y menos controles. La vista para principiantes conserva la lista de octavas, la posición de las teclas y los botones Alt+N y Ctrl+Mayús+N. El campo de frecuencia incluye un ejemplo de escritura directa, 435.
- El modo visual muestra las cuerdas y clavijas del ukelele, guitarra, bajo y violín. Para las dos afinaciones de ukelele indica el sentido de giro en el clavijero del dibujo. La cuerda y su clavija usan los colores del teclado.
- La ayuda para principiantes explica la ubicación de las clavijas en pianos verticales y de cola y en el ukelele del esquema.

## Stroik 1.27

- Los perfiles nuevos arrancan en el modo híbrido con altavoces. Un plan ascendente de piano empieza en A0. Stroik conserva los ajustes guardados.
- Elige cents, hercios o ambas unidades en el orden deseado. Puedes comprobar una quinta en cada quinta posición del plan.
- El diapasón incluye calibración de fábrica para 71 notas y armónicos superiores más suaves en los graves. Para avanzar en el modo diapasón se requieren dos golpes breves separados por silencio.
- El interruptor indica si el mapa está activo. Volver a la afinación estándar conserva las mediciones.
- El calibrador 1.0.2 para Windows incluye reproducción automática y regulación de armónicos superiores de graves. Ctrl+O abre el JSON y Ctrl+S guarda en el mismo archivo. Ambas ediciones leen los archivos de calibración antiguos y nuevos.
- Escribe una nota como C4 en la lista. Ctrl+Arriba/Abajo cambia de octava. Alt+M activa o desactiva el micrófono.

- Para la primera descarga, usa el ZIP completo de Windows. Extráelo en una carpeta para tener juntos Stroik.exe, Stroik-Kalibrator.exe, las guías y las sumas de verificación.
- Si el calibrador falta o está desactualizado, Stroik ofrece descargarlo al iniciar. Tras rechazar, no se repite la misma oferta. En Ajustes puedes desactivar la comprobación al iniciar y seguir comprobándolo manualmente.
- Tras confirmar, Stroik verifica tamaño, SHA-256 y versión, y guarda el calibrador junto a su EXE. El calibrador 1.0.1 muestra su versión en el título de la ventana.

- Stroik guarda los ajustes en `Stroik.settings.json`, junto a `Stroik.exe`. Los registros, los archivos de actualización y la biblioteca de NVDA están en `Stroik-data`. Para trasladar el programa con sus datos, copia toda la carpeta.
- En el primer inicio, Stroik conserva el perfil, el mapa del instrumento y la calibración del diapasón. Hace una copia de `%LOCALAPPDATA%\Stroik` en `Stroik-data\migracja-*`. Los ajustes junto al EXE tienen prioridad. Solo borra la carpeta antigua tras comprobar la copia.
- Extrae el ZIP en una carpeta con permiso de escritura. Si hay un archivo bloqueado o se deniega el acceso, Stroik conserva los datos de origen pendientes y vuelve a intentarlo en el próximo inicio.
- Si el archivo de ajustes antiguo está bloqueado temporalmente, Stroik espera antes de crear un perfil. Cuando se desbloquee, el siguiente inicio recuperará los ajustes existentes.

- En el híbrido con altavoces, active la opción de dos golpes. Tras un resultado afinado, la referencia queda en silencio para el gesto. Sin gesto se repite la misma nota. Si está desafinada, se respeta la pausa elegida de 0–60 segundos.
- La4 = 440 Hz es la referencia habitual para pianos de posguerra. Los de preguerra podían estar diseñados para un tono más bajo. Consulte a un técnico antes de subir el tono de un piano antiguo.
- En **Mapa del instrumento**, elija octava, nota y 1–10 golpes. Inicie el mapa, deje apagar cada golpe y espere el mensaje. La frecuencia media en hercios se asigna a la nota elegida. Pase a la siguiente en la lista, con el botón o con dos golpes después de guardar. Finalizar detiene el micrófono. Ctrl+S guarda JSON. Active el mapa para la medición y el diapasón. Las notas ausentes usan el tono estándar. El archivo sirve en ambas plataformas.
- El calibrador de Windows reúne 88 notas en una lista y ofrece armónicos 0–200 % y volumen 0–150 % por nota. 100 % es la referencia de Stroik. Alt+U reproduce, Ctrl+S guarda JSON. Abra el archivo desde los ajustes de Stroik en ambas plataformas para ajustar timbre y nivel.
- Los ajustes tienen volúmenes independientes de diapasón y monitorización del micrófono. Windows también muestra sesiones activas separadas en el mezclador del sistema. Se usa la salida de audio predeterminada. Monitorice con auriculares.

- El la de la contraoctava recibe el mismo apoyo armónico que las notas inferiores. Ambas plataformas usan el mismo timbre sin transposición. La audibilidad del grave depende de los altavoces.
- El híbrido clásico empieza inmediatamente sin tutorial. La vista para principiantes lee primero las indicaciones. Se conserva el comportamiento de Windows y se añade a Android.
- La pausa tras el resultado admite 0–60 segundos, incluidos 1 y 2. Con 0, la referencia se reanuda al terminar realmente la voz. El nuevo valor predeterminado es 0; se conservan las pausas guardadas de Windows. Android ofrece deslizador y entrada numérica.
- Android oculta posiciones en la lista clásica. Se añaden descripciones de métodos para principiantes y selección de teclas negras con izquierda/derecha. La síntesis de la aplicación lee resultados y tutoriales incluso con TalkBack para conocer el final de la voz; TalkBack gestiona la navegación.

Afinador de Windows accesible para músicos ciegos, con baja visión y videntes.
Idioma y tema oscuro se eligen en Ajustes. Idiomas: Polski, English, Deutsch,
Русский, Français, Español. La elección se conserva en los perfiles JSON.

## Métodos

- Diapasón: referencia para afinar de oído, manual o automática.
- Electrónico: active el micrófono, toque una nota y apáguela.
  El resultado indica dirección y desviación.
- Híbrido con altavoces: referencia y micrófono alternan. Tras el resultado,
  espera a que termine la voz y una pausa ajustable de 0–60 segundos (0 por defecto).
  En la vista para principiantes, los consejos se leen antes de la referencia.
- Híbrido con auriculares: referencia y micrófono simultáneos. Active la
  monitorización solo con auriculares para evitar la realimentación acústica.

## Uso

Alt+N o Ctrl+N selecciona la siguiente nota del plan; con Mayús, la anterior.
En la lista, arriba/abajo eligen teclas blancas e izquierda/derecha solo negras.
I/S eligen notas alteradas. Alt+U da un golpe en modo manual o pausa/reanuda el
automático. Los campos numéricos aceptan punto y coma; arriba/abajo cambia su valor.
Ctrl+S guarda un perfil, Ctrl+Q cierra. F1 abre consejos accesibles por teclado.
La vista clásica es breve; la de principiantes incluye explicaciones y posición
de las teclas.

En modo diapasón, solo la casilla de dos golpes controla el micrófono. Primero
se necesita silencio; la referencia no cuenta como gesto. Con esta opción,
el intervalo automático mínimo es 6,5 segundos. NVDA 2024.1 o posterior informa
del fin de los consejos iniciales; el estado de voz requiere NVDA 2026.3.
Otros lectores disponen de un botón para empezar después de los consejos.
Biblioteca LGPL: THIRD_PARTY_NOTICES.md.

## Instrumentos y medición

Hay modos para piano, guitarra, ukelele, violín, bajo y afinación cromática.
El plan para piano puede ser ascendente o partir del centro hacia la izquierda
y después hacia la derecha. Con 85 teclas empieza en sol4 y con 88 en la4.
El orden por quintas abarca siete semitonos por lado y el personalizado admite
un intervalo de 1 a 87 semitonos. Ambos incluyen los semitonos intermedios.

La comprobación de consonancia puede desactivarse o usar una quinta, una octava,
una serie de tercera mayor, cuarta, quinta y octava, o notas personalizadas.
El plan desde el centro usa quintas por defecto. La entrada `c4,g4,a4` comprueba
los pares do4–sol4 y do4–la4. La medición simultánea es experimental, pues un
armónico puede simular otra nota. Compruebe también por separado. Las quintas
temperadas pueden producir batimientos y el piano puede requerir octavas estiradas.

En Ajustes puede regular el volumen de los avisos de Stroik del 0 al 100 %.
Al 0 %, el modo híbrido omite la espera de la síntesis de voz.

Los golpes demasiado débiles o fuertes falsean las lecturas. Toque uniformemente,
evite la saturación y ajuste la sensibilidad. 440 Hz es el estándar; consulte
a un técnico antes de aumentar la tensión de un instrumento antiguo. Corrija
el micrófono solo con una referencia conocida. El audio no se guarda. Los
armónicos ayudan a las notas graves; los altavoces pequeños siguen limitados.
Rojo indica desafinado y verde dentro de tolerancia; el texto sigue disponible.

## Perfiles, actualizaciones y proyecto

JSON guarda método, instrumento, nota, idioma, tema y opciones de actualización.
Puede desactivar la comprobación automática y ajustar su intervalo. Las versiones
nuevas muestran los cambios; la descarga se verifica con SHA-256. Se sustituye
el EXE y se reinicia el programa. Guárdelo en una carpeta con permiso de escritura.

Creado por Proszczok con Codex. Idea original: Witold. Licencia MIT.

https://github.com/proszczok2002/Stroik · https://proszczok.pl/

Apoyo: https://paypal.me/proszczok · https://revolut.me/r_rosiejka

[Android](android/README.es.md) · [English](README.en.md) · [Polski](README.md)
