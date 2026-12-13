# Interfaces inteligentes - Práctica 10 - Interfaces Multimodales (Parte 2)

Autor: Javier Acosta Portocarrero

En esta práctica he trabajado con los distintos sensores del móvil utilizando el nuevo Input System de Unity. Por un lado, he creado una interfaz en la que se muestran los valores obtenidos de los sensores y, por otro, he utilizado el acelerómetro, la brújula, el GPS y la pantalla táctil para controlar el personaje de una práctica anterior desde un dispositivo Android.

## Ejercicio 1

En este primer ejercicio creé una interfaz de usuario utilizando TextMeshPro para mostrar los valores de los distintos sensores del móvil. Para gestionar la lectura de estos valores creé el script `SensorManager`.

Al comenzar la ejecución, recorro los dispositivos de entrada disponibles mediante `InputSystem.devices` y, si son de tipo `Sensor`, los habilito utilizando `InputSystem.EnableDevice()`, ya que por defecto estos sensores están deshabilitados. También activo la brújula mediante `Input.compass.enabled` e inicio el servicio de localización utilizando `Input.location.Start()`.

En el método `Update()` voy actualizando los textos de la interfaz con los valores del acelerómetro, giroscopio, gravedad, orientación, aceleración lineal, campo magnético, luz ambiental, presión atmosférica, proximidad y humedad. Para obtener estos valores utilizo `ReadValue()` sobre el control correspondiente de cada sensor, comprobando previamente que esté disponible en el dispositivo. En caso de que no lo esté, se muestra el mensaje «No disponible» en el apartado correspondiente de la interfaz. También se muestran el rumbo obtenido de la brújula y la latitud y longitud obtenidas mediante el GPS.

Por último, utilicé el método `OnDestroy()` para desactivar los sensores y la brújula, además de detener el servicio de localización al finalizar la ejecución si este se encuentra activo.

### Pruebas de ejecución

Como dispongo de un iPhone y la aplicación se ha compilado para Android, tuve que pedirle a mi novia que realizara las pruebas y grabara los vídeos utilizando su móvil. Por este motivo, las pruebas no se realizaron en el laboratorio y en el jardín de la ESIT, tal y como se indica en el enunciado, sino dentro de mi piso y en la calle, pudiendo igualmente observar las diferencias entre los valores obtenidos por los sensores en interiores y exteriores.

En los siguientes vídeos se puede observar cómo se van actualizando los valores de los distintos sensores en la interfaz durante la ejecución de la aplicación.

En interior:
![Vídeo de funcionamiento del panel de sensores dentro de mi piso](./media/panel-interior.gif)
En exterior:
![Vídeo de funcionamiento del panel de sensores en la calle](./media/panel-exterior.gif)

## Ejercicio 2

En este segundo ejercicio he utilizado los sensores del móvil para controlar el desplazamiento y la orientación del personaje, además de utilizar la pantalla táctil para realizar ataques. Para implementar estas funcionalidades creé el script `MobilePlayerController`.

### Orientación del personaje mediante la brújula

Para que el personaje se mantenga orientado hacia el norte utilizo el valor de `Input.compass.trueHeading`, una vez activadas la brújula y la localización. También establezco la orientación de la pantalla en horizontal izquierda mediante `Screen.orientation = ScreenOrientation.LandscapeLeft`.

A partir del rumbo obtenido calculo el ángulo de rotación del personaje sobre el eje Y, utilizando la variable `headingOffset` para poder ajustar su orientación desde el Inspector. Para evitar que los cambios en la orientación del móvil provoquen giros bruscos utilizo `Quaternion.Slerp()`, interpolando entre la rotación actual y la rotación objetivo. De esta manera, si el personaje no se está desplazando y únicamente cambia su orientación, se mantienen a cero los parámetros de movimiento del Animator.

### Desplazamiento mediante el acelerómetro

Para implementar el desplazamiento del personaje utilizo `Accelerometer.current.acceleration.ReadValue()`, obteniendo los valores de los ejes X y Z. El eje X se utiliza para el desplazamiento lateral, mientras que el eje Z se utiliza para avanzar o retroceder, invirtiendo su valor para que el movimiento se corresponda con la inclinación del móvil.

También he definido una zona muerta de 0,1 para evitar que pequeñas inclinaciones o vibraciones del dispositivo provoquen el desplazamiento del personaje. Utilizo `Vector3.ClampMagnitude()` para limitar la magnitud del vector de movimiento y evitar que el personaje pueda desplazarse a mayor velocidad en diagonal que en una sola dirección.

El desplazamiento se realiza utilizando `transform.right` y `transform.forward`, de modo que el movimiento se produce respecto a la orientación del personaje sin modificar la dirección hacia la que mira. Al utilizar directamente los valores obtenidos del acelerómetro, en lugar de limitarme a comprobar si se supera un determinado umbral, consigo que la velocidad de desplazamiento sea proporcional a la inclinación del dispositivo, hasta alcanzar la velocidad máxima establecida mediante `movementSpeed`.

Para controlar las animaciones de movimiento utilizo los parámetros `MoveX` y `MoveZ` del Animator, a los que asigno los valores del vector de movimiento. Estos parámetros permiten seleccionar las animaciones de desplazamiento en las distintas direcciones, o mantener al personaje en Idle cuando ambos valores son cero.

### Limitación del desplazamiento mediante GPS

Para limitar la zona en la que se puede desplazar el personaje utilizo `Input.location.lastData`, de donde obtengo la latitud y la longitud del dispositivo. Definí cuatro variables públicas (`minLatitude`, `maxLatitude`, `minLongitude` y `maxLongitude`) para poder establecer desde el Inspector los límites de la zona permitida.

Mientras el GPS no proporcione una posición válida, el personaje se mantiene en Idle. Una vez obtenida la posición, compruebo si el dispositivo se encuentra dentro del rango establecido. Si sale de este rango, se deja de procesar el acelerómetro, se ponen a cero los parámetros de movimiento y comienza a aumentar un contador de tiempo. Si se superan los 5 segundos (valor modificable desde el Inspector), se reinician los triggers de ataque y salto.

Al volver a entrar en el rango permitido, se reinicia el contador y se recupera el estado de movimiento mediante `animator.Play("RFA_Movement", 0, 0f)`, poniendo inicialmente a cero los parámetros de movimiento.

### Ataque y salto

Para activar el ataque compruebo si se ha pulsado la pantalla mediante `Touchscreen.current.primaryTouch.press.wasPressedThisFrame`. Al detectar una nueva pulsación, activo el trigger `Attack` del Animator mediante `SetTrigger()`, evitando que se lance continuamente la animación al mantener el dedo sobre la pantalla.

Para el salto utilizo el eje Y del acelerómetro y comparo su valor con el obtenido en el frame anterior. Si la diferencia supera el umbral establecido en `jumpThreshold`, cuyo valor por defecto es 0,5, activo el trigger `Jump`. Además, he añadido un tiempo de espera de un segundo entre saltos para evitar que un mismo movimiento brusco del móvil provoque varios saltos consecutivos.

### Controles

| Acción con el móvil | Acción del personaje |
| --- | --- |
| Girar el móvil | Reorientarse hacia el norte |
| Mantener el móvil sin inclinación en los ejes de movimiento | Idle |
| Inclinar hacia delante o hacia atrás | Desplazamiento hacia delante o hacia atrás |
| Inclinar hacia la izquierda o hacia la derecha | Desplazamiento lateral |
| Combinar inclinaciones | Desplazamiento en diagonal |
| Tocar la pantalla | Attack |
| Realizar un movimiento brusco hacia arriba | Activar el trigger Jump |
| Salir del rango de coordenadas permitido | Detener el desplazamiento |

### Prueba de ejecución

Al igual que en el ejercicio anterior, para realizar las pruebas de este ejercicio utilicé el móvil Android de mi novia, debido a que mi dispositivo es un iPhone.

En el siguiente vídeo se puede comprobar el funcionamiento del desplazamiento del personaje utilizando el acelerómetro del móvil. Se muestra cómo el personaje se desplaza más rápido o más lento en función de la inclinación del dispositivo, así como la ejecución de la animación de ataque al tocar la pantalla.

![Vídeo de funcionamiento del personaje](./media/movimiento-personaje.gif)

## Resultados de la práctica

En esta práctica he aprendido a utilizar los sensores del móvil como dispositivos de entrada en Unity, además de comprobar que es necesario verificar su disponibilidad antes de intentar obtener datos de ellos. Lo más destacable ha sido poder sustituir los controles habituales del personaje por las inclinaciones y movimientos del propio dispositivo, aprovechando los valores del acelerómetro para controlar su velocidad y combinando este sensor con la brújula, el GPS y la pantalla táctil.