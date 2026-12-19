# Stroik Android 1.14

- Stroik incluye una nueva calibración de fábrica del diapasón para las 88 notas de A0 a C8. El volumen y los armónicos se ajustan por nota. Las calibraciones personalizadas siguen teniendo prioridad.
- Si una nota fuerte o un par de notas supera el rango de la señal, Stroik reduce el nivel de toda la señal. Se mantiene el equilibrio entre las notas y sus armónicos sin recortar los picos.

## 1.12

- Las acciones de accesibilidad y las flechas del teclado mueven el control una nota en cada dirección, siguiendo el orden de afinación seleccionado.

- Los perfiles nuevos arrancan en el modo híbrido con altavoces. Un plan ascendente de piano empieza en A0. Stroik conserva los ajustes guardados.
- Elige cents, hercios o ambas unidades en el orden deseado. Puedes comprobar una quinta en cada quinta posición del plan.
- El diapasón incluye calibración de fábrica para 71 notas y armónicos superiores más suaves en los graves. Para avanzar en el modo diapasón se requieren dos golpes breves separados por silencio.
- El interruptor indica si el mapa está activo. Volver a la afinación estándar conserva las mediciones.
- El calibrador 1.0.2 para Windows incluye reproducción automática y regulación de armónicos superiores de graves. Ctrl+O abre el JSON y Ctrl+S guarda en el mismo archivo. Ambas ediciones leen los archivos de calibración antiguos y nuevos.
- El control permite escribir una nota como C4 y cambiar de octava con acciones de TalkBack. Con «Mantener la pantalla activa», apagar la pantalla manualmente silencia los resultados. Si se desactiva la opción, los resultados se anuncian con la pantalla apagada.

- En el híbrido con altavoces, active la opción de dos golpes. Tras un resultado afinado, la referencia queda en silencio para el gesto. Sin gesto se repite la misma nota. Si está desafinada, se respeta la pausa elegida de 0–60 segundos.
- La4 = 440 Hz es la referencia habitual para pianos de posguerra. Los de preguerra podían estar diseñados para un tono más bajo. Consulte a un técnico antes de subir el tono de un piano antiguo.
- En **Mapa del instrumento**, elija octava, nota y 1–10 golpes. Inicie el mapa, deje apagar cada golpe y espere el mensaje. La frecuencia media en hercios se asigna a la nota elegida. Pase a la siguiente en la lista, con el botón o con dos golpes después de guardar. Finalizar detiene el micrófono. Ctrl+S guarda JSON. Active el mapa para la medición y el diapasón. Las notas ausentes usan el tono estándar. El archivo sirve en ambas plataformas.
- El calibrador de Windows reúne 88 notas en una lista y ofrece armónicos 0–200 % y volumen 0–150 % por nota. 100 % es la referencia de Stroik. Alt+U reproduce, Ctrl+S guarda JSON. Abra el archivo desde los ajustes de Stroik en ambas plataformas para ajustar timbre y nivel.
- Los ajustes tienen volúmenes independientes de diapasón y monitorización del micrófono. Windows también muestra sesiones activas separadas en el mezclador del sistema. Se usa la salida de audio predeterminada. Monitorice con auriculares.

- El la de la contraoctava recibe el mismo apoyo armónico que las notas inferiores. Ambas plataformas usan el mismo timbre sin transposición. La audibilidad del grave depende de los altavoces.
- El híbrido clásico empieza inmediatamente sin tutorial. La vista para principiantes lee primero las indicaciones. Se conserva el comportamiento de Windows y se añade a Android.
- La pausa tras el resultado admite 0–60 segundos, incluidos 1 y 2. Con 0, la referencia se reanuda al terminar realmente la voz. El nuevo valor predeterminado es 0; se conservan las pausas guardadas de Windows. Android ofrece deslizador y entrada numérica.
- Android oculta posiciones en la lista clásica. Se añaden descripciones de métodos para principiantes y selección de teclas negras con izquierda/derecha. La síntesis de la aplicación lee resultados y tutoriales incluso con TalkBack para conocer el final de la voz; TalkBack gestiona la navegación.

Afinador de Android accesible para músicos ciegos, con baja visión y videntes.
Idioma y tema oscuro se eligen en Ajustes. Idiomas: Polski, English, Deutsch,
Русский, Français, Español. La elección se conserva en los perfiles JSON.

## Métodos

Diapasón: referencia manual o automática para afinar de oído. Electrónico: active el micrófono, toque una nota y apáguela; el resultado indica dirección y desviación. Híbrido con altavoces: referencia, extinción, medición del instrumento, lectura del resultado y repetición. Híbrido con auriculares: referencia y micrófono simultáneos. Active la monitorización del micrófono solo con auriculares para evitar realimentación acústica.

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

En la pantalla del afinador, el doble toque con dos dedos de SandFly puede
activar directamente el micrófono en los modos electrónico e híbrido si el gesto
controla la reproducción multimedia. Android pide permiso para usar el micrófono
la primera vez.

Los golpes demasiado débiles o fuertes falsean las lecturas. Toque uniformemente,
evite la saturación y ajuste la sensibilidad. 440 Hz es el estándar; consulte
a un técnico antes de aumentar la tensión de un instrumento antiguo. Corrija
el micrófono solo con una referencia conocida. El audio no se guarda. Los
armónicos ayudan a las notas graves; los altavoces pequeños siguen limitados.
Rojo indica desafinado y verde dentro de tolerancia; el texto sigue disponible.

## Perfiles, actualizaciones y proyecto

JSON guarda método, instrumento, nota, idioma, tema y opciones de actualización.
Puede desactivar la comprobación automática y ajustar su intervalo. Las versiones
nuevas muestran los cambios; la descarga se verifica con SHA-256. Android solicita confirmación antes de cada instalación.

Creado por Proszczok con Codex. Idea original: Witold. Licencia MIT.

https://github.com/proszczok2002/Stroik · https://proszczok.pl/

Apoyo: https://paypal.me/proszczok · https://revolut.me/r_rosiejka


## Android / TalkBack

Use TalkBack para navegar. Los tres botones de página están abajo en una fila. Los deslizadores cambian números; un doble toque abre la entrada numérica. Un único botón alterna el micrófono. Con la pantalla apagada, la síntesis del sistema puede leer resultados; velocidad y pantalla activa están en Ajustes. La voz elegida debe instalarse en Android. El híbrido con altavoces espera a su propia síntesis de voz. Las actualizaciones siempre requieren confirmación de Android; no se instalan en silencio.
